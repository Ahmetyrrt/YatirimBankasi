using MySqlConnector;
using System.Data;

namespace YatirimBankasi.Infrastructure.Database
{
    public class MySqlConnectionFactory
    {
        private readonly string _connectionString;

        public MySqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        // Metodun adý: CreateConnection
        // Parametre: YOK (Boþ parantez)
        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}