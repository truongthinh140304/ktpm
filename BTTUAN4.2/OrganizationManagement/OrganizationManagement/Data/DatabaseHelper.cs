using Microsoft.Data.Sqlite;

namespace OrganizationManagement
{
    /// <summary>
    /// Helper class for database operations
    /// </summary>
    public static class DatabaseHelper
    {
        private static readonly string ConnectionString = "Data Source=OrganizationDB.db";

        /// <summary>
        /// Initialize the database and create tables if not exists
        /// </summary>
        public static void InitializeDatabase()
        {
            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            string createTableQuery = @"
                CREATE TABLE IF NOT EXISTS ORGANIZATION (
                    OrgID INTEGER PRIMARY KEY AUTOINCREMENT,
                    OrgName VARCHAR(255) NOT NULL UNIQUE,
                    Address VARCHAR(255),
                    Phone VARCHAR(20),
                    Email VARCHAR(100),
                    CreatedDate DATETIME DEFAULT CURRENT_TIMESTAMP
                )";

            using var command = new SqliteCommand(createTableQuery, connection);
            command.ExecuteNonQuery();
        }

        /// <summary>
        /// Get a new database connection
        /// </summary>
        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(ConnectionString);
        }
    }
}
