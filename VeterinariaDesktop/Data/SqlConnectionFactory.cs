using Microsoft.Data.SqlClient;

namespace VeterinariaDesktop.Data
{
    public class SqlConnectionFactory
    {
        private readonly string _connectionString =
        @"Server=localhost;Database=VeterinariaDesktop;Trusted_Connection=True;TrustServerCertificate=True;";

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}