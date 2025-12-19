// Repositories/UsuarioRepository.cs
using CrudUsuariosAPI.Models;
using CrudUsuariosAPI.Data;
using MySql.Data.MySqlClient;

namespace CrudUsuariosAPI.Repositories
{
    public class UsuarioRepository
    {
        private readonly DatabaseConnection _db;

        public UsuarioRepository(DatabaseConnection db)
        {
            _db = db;
        }

        public async Task<int> CrearUsuario(Usuario usuario, List<int> rolesIds)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();

            try
            {
                string query = "INSERT INTO usuarios (nombre, email, password) VALUES (@nombre, @email, @password)";
                using var cmd = new MySqlCommand(query, conn, transaction);
                cmd.Parameters.AddWithValue("@nombre", usuario.Nombre);
                cmd.Parameters.AddWithValue("@email", usuario.Email);
                cmd.Parameters.AddWithValue("@password", usuario.Password);
                await cmd.ExecuteNonQueryAsync();

                var idCmd = new MySqlCommand("SELECT LAST_INSERT_ID()", conn, transaction);
                long userId = Convert.ToInt64(await idCmd.ExecuteScalarAsync());

                foreach (int rolId in rolesIds)
                {
                    string queryRol = "INSERT INTO usuario_roles (usuario_id, rol_id) VALUES (@usuarioId, @rolId)";
                    using var cmdRol = new MySqlCommand(queryRol, conn, transaction);
                    cmdRol.Parameters.AddWithValue("@usuarioId", userId);
                    cmdRol.Parameters.AddWithValue("@rolId", rolId);
                    await cmdRol.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return (int)userId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Usuario>> ObtenerTodos()
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = @"SELECT u.id, u.nombre, u.email, u.activo, u.fecha_creacion,
                            r.id as rol_id, r.nombre as rol_nombre, r.descripcion as rol_descripcion
                            FROM usuarios u
                            LEFT JOIN usuario_roles ur ON u.id = ur.usuario_id
                            LEFT JOIN roles r ON ur.rol_id = r.id
                            ORDER BY u.id";

            using var cmd = new MySqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            var usuariosDict = new Dictionary<int, Usuario>();

            while (await reader.ReadAsync())
            {
                int userId = reader.GetInt32(reader.GetOrdinal("id"));

                if (!usuariosDict.ContainsKey(userId))
                {
                    usuariosDict[userId] = new Usuario
                    {
                        Id = userId,
                        Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                        Email = reader.GetString(reader.GetOrdinal("email")),
                        Activo = reader.GetBoolean(reader.GetOrdinal("activo")),
                        FechaCreacion = reader.GetDateTime(reader.GetOrdinal("fecha_creacion"))
                    };
                }

                if (!reader.IsDBNull(reader.GetOrdinal("rol_id")))
                {
                    usuariosDict[userId].Roles.Add(new Rol
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("rol_id")),
                        Nombre = reader.GetString(reader.GetOrdinal("rol_nombre")),
                        Descripcion = reader.GetString(reader.GetOrdinal("rol_descripcion"))
                    });
                }
            }

            return usuariosDict.Values.ToList();
        }

        public async Task<Usuario?> ObtenerPorId(int id)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = @"SELECT u.id, u.nombre, u.email, u.activo, u.fecha_creacion,
                            r.id as rol_id, r.nombre as rol_nombre, r.descripcion as rol_descripcion
                            FROM usuarios u
                            LEFT JOIN usuario_roles ur ON u.id = ur.usuario_id
                            LEFT JOIN roles r ON ur.rol_id = r.id
                            WHERE u.id = @id";

            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();

            Usuario? usuario = null;

            while (await reader.ReadAsync())
            {
                if (usuario == null)
                {
                    usuario = new Usuario
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("id")),
                        Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                        Email = reader.GetString(reader.GetOrdinal("email")),
                        Activo = reader.GetBoolean(reader.GetOrdinal("activo")),
                        FechaCreacion = reader.GetDateTime(reader.GetOrdinal("fecha_creacion"))
                    };
                }

                if (!reader.IsDBNull(reader.GetOrdinal("rol_id")))
                {
                    usuario.Roles.Add(new Rol
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("rol_id")),
                        Nombre = reader.GetString(reader.GetOrdinal("rol_nombre")),
                        Descripcion = reader.GetString(reader.GetOrdinal("rol_descripcion"))
                    });
                }
            }

            return usuario;
        }

        public async Task<bool> ActualizarUsuario(int id, ActualizarUsuarioDto dto)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = "UPDATE usuarios SET nombre = @nombre, email = @email, activo = @activo WHERE id = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@nombre", dto.Nombre);
            cmd.Parameters.AddWithValue("@email", dto.Email);
            cmd.Parameters.AddWithValue("@activo", dto.Activo);

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> ActualizarRoles(int usuarioId, List<int> rolesIds)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();
            using var transaction = await conn.BeginTransactionAsync();

            try
            {
                string deleteQuery = "DELETE FROM usuario_roles WHERE usuario_id = @usuarioId";
                using var deleteCmd = new MySqlCommand(deleteQuery, conn, transaction);
                deleteCmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                await deleteCmd.ExecuteNonQueryAsync();

                foreach (int rolId in rolesIds)
                {
                    string insertQuery = "INSERT INTO usuario_roles (usuario_id, rol_id) VALUES (@usuarioId, @rolId)";
                    using var insertCmd = new MySqlCommand(insertQuery, conn, transaction);
                    insertCmd.Parameters.AddWithValue("@usuarioId", usuarioId);
                    insertCmd.Parameters.AddWithValue("@rolId", rolId);
                    await insertCmd.ExecuteNonQueryAsync();
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                return false;
            }
        }

        public async Task<bool> EliminarUsuario(int id)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = "DELETE FROM usuarios WHERE id = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);

            int rowsAffected = await cmd.ExecuteNonQueryAsync();
            return rowsAffected > 0;
        }

        public async Task<bool> ExisteEmail(string email)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = "SELECT COUNT(*) FROM usuarios WHERE email = @email";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@email", email);

            long count = Convert.ToInt64(await cmd.ExecuteScalarAsync());
            return count > 0;
        }
    }
}
