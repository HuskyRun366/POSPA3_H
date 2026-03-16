using Microsoft.Data.Sqlite;

namespace ChatServer;

public class Database
{
    private const string ConnectionString = "Data Source=chat.db";

    public void Initialize()
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE IF NOT EXISTS users (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                username TEXT UNIQUE NOT NULL,
                password TEXT NOT NULL,
                color TEXT DEFAULT '#FFFFFF',
                profile_image TEXT DEFAULT ''
            );
            CREATE TABLE IF NOT EXISTS rooms (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT UNIQUE NOT NULL
            );
            CREATE TABLE IF NOT EXISTS messages (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                user_id INTEGER NOT NULL,
                room_name TEXT NOT NULL,
                content TEXT NOT NULL,
                timestamp TEXT NOT NULL,
                FOREIGN KEY (user_id) REFERENCES users(id)
            );
            CREATE TABLE IF NOT EXISTS private_messages (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                from_id INTEGER NOT NULL,
                to_id INTEGER NOT NULL,
                content TEXT NOT NULL,
                timestamp TEXT NOT NULL,
                FOREIGN KEY (from_id) REFERENCES users(id),
                FOREIGN KEY (to_id) REFERENCES users(id)
            );
        ";
        cmd.ExecuteNonQuery();

        // default room
        cmd.CommandText = "INSERT OR IGNORE INTO rooms (name) VALUES ('Allgemein')";
        cmd.ExecuteNonQuery();
    }

    public bool RegisterUser(string username, string password)
    {
        try
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO users (username, password) VALUES (@u, @p)";
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch { return false; }
    }

    public (int id, string color, string image)? LoginUser(string username, string password)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, color, profile_image FROM users WHERE username = @u AND password = @p";
        cmd.Parameters.AddWithValue("@u", username);
        cmd.Parameters.AddWithValue("@p", password);
        using var reader = cmd.ExecuteReader();
        if (reader.Read())
            return (reader.GetInt32(0), reader.GetString(1), reader.GetString(2));
        return null;
    }

    public int? GetUserId(string username)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id FROM users WHERE username = @u";
        cmd.Parameters.AddWithValue("@u", username);
        var result = cmd.ExecuteScalar();
        return result != null ? Convert.ToInt32(result) : null;
    }

    public List<string> GetRooms()
    {
        var rooms = new List<string>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT name FROM rooms ORDER BY name";
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            rooms.Add(reader.GetString(0));
        return rooms;
    }

    public bool CreateRoom(string name)
    {
        try
        {
            using var conn = new SqliteConnection(ConnectionString);
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "INSERT INTO rooms (name) VALUES (@n)";
            cmd.Parameters.AddWithValue("@n", name);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch { return false; }
    }

    public void SaveMessage(int userId, string room, string content, string timestamp)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO messages (user_id, room_name, content, timestamp) VALUES (@u, @r, @c, @t)";
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@r", room);
        cmd.Parameters.AddWithValue("@c", content);
        cmd.Parameters.AddWithValue("@t", timestamp);
        cmd.ExecuteNonQuery();
    }

    public void SavePrivateMessage(int fromId, int toId, string content, string timestamp)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT INTO private_messages (from_id, to_id, content, timestamp) VALUES (@f, @t, @c, @ts)";
        cmd.Parameters.AddWithValue("@f", fromId);
        cmd.Parameters.AddWithValue("@t", toId);
        cmd.Parameters.AddWithValue("@c", content);
        cmd.Parameters.AddWithValue("@ts", timestamp);
        cmd.ExecuteNonQuery();
    }

    public List<(string username, string content, string color, string timestamp)> GetMessages(string room, int limit = 50)
    {
        var messages = new List<(string, string, string, string)>();
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT u.username, m.content, u.color, m.timestamp
            FROM messages m JOIN users u ON m.user_id = u.id
            WHERE m.room_name = @r
            ORDER BY m.id DESC LIMIT @l";
        cmd.Parameters.AddWithValue("@r", room);
        cmd.Parameters.AddWithValue("@l", limit);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            messages.Add((reader.GetString(0), reader.GetString(1), reader.GetString(2), reader.GetString(3)));
        messages.Reverse();
        return messages;
    }

    public void UpdateImage(int userId, string imageBase64)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE users SET profile_image = @i WHERE id = @id";
        cmd.Parameters.AddWithValue("@i", imageBase64);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }

    public void UpdateColor(int userId, string color)
    {
        using var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "UPDATE users SET color = @c WHERE id = @id";
        cmd.Parameters.AddWithValue("@c", color);
        cmd.Parameters.AddWithValue("@id", userId);
        cmd.ExecuteNonQuery();
    }
}
