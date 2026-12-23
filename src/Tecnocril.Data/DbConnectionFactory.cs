using System;
using System.Configuration;
using MySqlConnector;

namespace Tecnocril.Data
{
    public sealed class DbConnectionFactory
    {
        private readonly string _connectionString;

        public DbConnectionFactory()
        {
            var setting = ConfigurationManager.ConnectionStrings["TecnocrilMySql"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new InvalidOperationException("String de conexão 'TecnocrilMySql' não configurada no App.config.");

            _connectionString = setting.ConnectionString;
        }

        public DbConnectionFactory(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string inválida.", nameof(connectionString));

            _connectionString = connectionString;
        }

        public string ConnectionString => _connectionString;

        public MySqlConnection CreateConnection()
        {
            return new MySqlConnection(_connectionString);
        }
    }
}
