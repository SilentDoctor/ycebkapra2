using System;
using Npgsql;

namespace ArendaApp.Services
{
    /// <summary>
    /// Фабрика подключений к PostgreSQL.
    /// Строку подключения изменить здесь перед запуском.
    /// </summary>
    public static class DatabaseService
    {
        public static string ConnectionString { get; set; } =
            "Host=localhost;Port=5432;Database=rental_management;Username=postgres;Password=111";

        public static NpgsqlConnection CreateConnection()
            => new NpgsqlConnection(ConnectionString);

        /// <summary>Проверить доступность БД.</summary>
        public static bool TestConnection(out string error)
        {
            error = string.Empty;
            try
            {
                using var conn = CreateConnection();
                conn.Open();
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
