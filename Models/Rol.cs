// Models/Usuario.cs (y DTOs)

namespace CrudUsuariosAPI.Models
{
    // MODELO: Usuario
    // Representa la tabla "usuarios" en la base de datos
    
    public class Usuario
    {
        // Identificador único del usuario (PK en la BD)
        public int Id { get; set; }

        // Nombre del usuario
        public string Nombre { get; set; } = string.Empty;

        // Email del usuario
        // Normalmente debería ser único en la base de datos
        public string Email { get; set; } = string.Empty;

        // Contraseña del usuario
        //  En producción debe almacenarse HASHEADA
        public string Password { get; set; } = string.Empty;

        // Indica si el usuario está activo o deshabilitado
        public bool Activo { get; set; } = true;

        // Fecha en la que se creó el usuario
        public DateTime FechaCreacion { get; set; }

        // Lista de roles asociados al usuario
        // Relación muchos a muchos (usuarios ↔ roles)
        public List<Rol> Roles { get; set; } = new List<Rol>();
    }

    // MODELO: Rol
    // Representa la tabla "roles" en la base de datos

    public class Rol
    {
        // Identificador único del rol
        public int Id { get; set; }

        // Nombre del rol (Ej: Admin, Usuario, Cliente)
        public string Nombre { get; set; } = string.Empty;

        // Descripción del rol
        public string Descripcion { get; set; } = string.Empty;
    }

    // DTO: CrearUsuarioDto
    // Se usa para crear un nuevo usuario
   
    // DTO = Data Transfer Object
    // Sirve para recibir SOLO los datos necesarios
    // desde el frontend y proteger el modelo Usuario
    public class CrearUsuarioDto
    {
        // Nombre del usuario
        public string Nombre { get; set; } = string.Empty;

        // Email del usuario
        public string Email { get; set; } = string.Empty;

        // Contraseña sin hashear (solo para registro)
        public string Password { get; set; } = string.Empty;

        // Lista de IDs de los roles asignados al usuario
        public List<int> RolesIds { get; set; } = new List<int>();
    }

    // DTO: ActualizarUsuarioDto
    // Se usa para actualizar los datos básicos del usuario

    public class ActualizarUsuarioDto
    {
        // Nuevo nombre del usuario
        public string Nombre { get; set; } = string.Empty;

        // Nuevo email del usuario
        public string Email { get; set; } = string.Empty;

        // Permite activar o desactivar el usuario
        public bool Activo { get; set; }
    }

    // DTO: ActualizarRolesDto
    // Se usa para actualizar los roles de un usuario
 
    public class ActualizarRolesDto
    {
        // Lista de IDs de roles que tendrá el usuario
        public List<int> RolesIds { get; set; } = new List<int>();
    }

   
    // CLASE GENÉRICA: ApiResponse<T>
    // Respuesta estándar de toda la API

    // T representa el tipo de dato que se devuelve:
    // - Usuario
    // - List<Usuario>
    // - bool
    // - int
    public class ApiResponse<T>
    {
        // Indica si la operación fue exitosa
        public bool Success { get; set; }

        // Mensaje descriptivo del resultado
        public string Message { get; set; } = string.Empty;

        // Datos devueltos por la API (opcional)
        public T? Data { get; set; }
    }
}
