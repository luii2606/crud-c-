// Data/DatabaseConnection.cs
using MySql.Data.MySqlClient;
using Microsoft.Extensions.Configuration;

namespace CrudUsuariosAPI.Data
{
    public class DatabaseConnection
    {
        private readonly string _connectionString;

        public DatabaseConnection(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("MySQL") 
                ?? throw new ArgumentNullException("Connection string no configurada");
        }

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}