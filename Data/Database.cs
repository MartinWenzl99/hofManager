using System.Data.SQLite;
using System.IO;

namespace HofManager.Data
{
    public static class Database
    {
        private static readonly string DbPath = Path.Combine(Directory.GetCurrentDirectory(), "fuhrpark.db");
        private static readonly string ConnectionString = $"Data Source={DbPath}";

        public static SQLiteConnection GetConnection()
        {
            if (!File.Exists(DbPath))
                InitializeDatabase();
            return new SQLiteConnection(ConnectionString);
        }

        private static void InitializeDatabase()
        {
            SQLiteConnection.CreateFile(DbPath);
            using var conn = new SQLiteConnection(ConnectionString);
            conn.Open();
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"
            CREATE TABLE Fuhrpark (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Typ TEXT NOT NULL, 
            TUEVIntervall INTEGER NULL,
            LetzterTUEV TEXT NULL,
            WartungsIntervall INTEGER NULL,
            LetzteWartung TEXT NULL
            );

            ";
            cmd.ExecuteNonQuery();
        }
    }
}
