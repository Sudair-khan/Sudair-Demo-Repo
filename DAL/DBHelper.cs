using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace DAL
{
    public static class DBHelper
    {
        private static readonly string _db_path = Path.Combine(Directory.GetCurrentDirectory(), "Data", "SalonDb.db");
        private static readonly string connection = $"Data Source={_db_path}"; // no space before '='

        static DBHelper()
        {
            string directory = Path.GetDirectoryName(_db_path); // use _db_path, not connection
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        public static SqliteConnection GetSqliteConnection()
        {
            // Do NOT use 'using' here, return a fresh connection
            return new SqliteConnection(connection);
        }
    }
}
