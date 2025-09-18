using System.Data;
using Microsoft.Data.SqlClient;

namespace Infrastructure.Data
{
    public class DbConnectionFactory
    {
        private static readonly string _connectionString =
            "Server=localhost\\SQLEXPRESS;Database=Paulo01DB;User Id=PauloDev;Password=12345678;TrustServerCertificate=True;";

        public static IDbConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }
    }
}
