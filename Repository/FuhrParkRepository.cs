using System.Data.SQLite;

public class FuhrparkRepository
{
   
    private static readonly string DbPath = Path.Combine(Directory.GetCurrentDirectory(), "fuhrpark.db");
    private readonly string _connectionString = $"Data Source={DbPath}";
   
   public FuhrparkRepository()
    {
        if (!File.Exists(DbPath))
            InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        SQLiteConnection.CreateFile(DbPath);
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS Fuhrpark (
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

    public List<FuhrparkItem> GetAll()
    {
        var list = new List<FuhrparkItem>();
        using (var con = new SQLiteConnection(_connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "SELECT * FROM Fuhrpark";

            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add(new FuhrparkItem
                    {
                        Id = reader.GetInt32(0),
                        Typ = reader.GetString(1),
                        Name = reader.GetString(2),
                        TUEVIntervall = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3),
                        LetzterTUEV = reader.IsDBNull(4) ? (DateTime?)null : reader.GetDateTime(4),
                        WartungsIntervall = reader.IsDBNull(5) ? (int?)null : reader.GetInt32(5),
                        LetzteWartung = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6)
                    });
                }
            }
        }
        return list;
    }

    public void Add(FuhrparkItem item)
    {
        using (var con = new SQLiteConnection(_connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Fuhrpark (Typ, Name, TUEVIntervall, LetzterTUEV, WartungsIntervall, LetzteWartung)
                VALUES (@typ, @name, @tuevIntervall, @letzterTUEV, @wartungsIntervall, @letzteWartung)";
            cmd.Parameters.AddWithValue("@typ", item.Name);
            cmd.Parameters.AddWithValue("@name", item.Typ);
            cmd.Parameters.AddWithValue("@tuevIntervall", (object)item.TUEVIntervall ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@letzterTUEV", (object)item.LetzterTUEV ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@wartungsIntervall", (object)item.WartungsIntervall ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@letzteWartung", (object)item.LetzteWartung ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
    }

    public void Update(FuhrparkItem item)
    {
        using var con = new SQLiteConnection(_connectionString);
        con.Open();
        using var cmd = con.CreateCommand();
        cmd.CommandText = @"
            UPDATE Fuhrpark
            SET LetzterTUEV = @letzterTUEV,
                LetzteWartung = @letzteWartung
            WHERE Id = @id";
        cmd.Parameters.AddWithValue("@letzterTUEV", (object)item.LetzterTUEV ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@letzteWartung", (object)item.LetzteWartung ?? DBNull.Value);
        cmd.Parameters.AddWithValue("@id", item.Id);

        cmd.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        using (var con = new SQLiteConnection(_connectionString))
        {
            con.Open();
            var cmd = con.CreateCommand();
            cmd.CommandText = "DELETE FROM Fuhrpark WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}
