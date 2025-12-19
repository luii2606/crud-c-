// Repositories/RolRepository.cs
using CrudUsuariosAPI.Models;
using CrudUsuariosAPI.Data;
using MySql.Data.MySqlClient;

namespace CrudUsuariosAPI.Repositories
{
    public class RolRepository
    {
        private readonly DatabaseConnection _db;

        public RolRepository(DatabaseConnection db)
        {
            _db = db;
        }

        public async Task<List<Rol>> ObtenerTodos()
        {
            var roles = new List<Rol>();

            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = "SELECT id, nombre, descripcion FROM roles ORDER BY id";
            using var cmd = new MySqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                roles.Add(new Rol
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("descripcion"))
                });
            }

            return roles;
        }

        public async Task<Rol?> ObtenerPorId(int id)
        {
            using var conn = _db.GetConnection();
            await conn.OpenAsync();

            string query = "SELECT id, nombre, descripcion FROM roles WHERE id = @id";
            using var cmd = new MySqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new Rol
                {
                    Id = reader.GetInt32(reader.GetOrdinal("id")),
                    Nombre = reader.GetString(reader.GetOrdinal("nombre")),
                    Descripcion = reader.IsDBNull(reader.GetOrdinal("descripcion"))
                        ? string.Empty
                        : reader.GetString(reader.GetOrdinal("descripcion"))
                };
            }

            return null;
        }
    }
}
