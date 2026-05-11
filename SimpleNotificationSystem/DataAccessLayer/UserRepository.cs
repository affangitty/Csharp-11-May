using Npgsql;
using SimpleNotificationSystem.Models;

namespace SimpleNotificationSystem.DataAccessLayer;

public class UserRepository
{
    public User Create(User user)
    {
        if (user is null) throw new ArgumentNullException(nameof(user));

        using var conn = OpenConnection();

        const string sql = @"
INSERT INTO users (name, email, phone_number)
VALUES (@name, @email, @phone)
RETURNING id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", user.Name);
        cmd.Parameters.AddWithValue("@email", user.Email);
        cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);

        user.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return user;
    }

    public User? GetByEmail(string email)
    {
        using var conn = OpenConnection();

        const string sql = @"
SELECT id, name, email, phone_number
FROM users
WHERE email = @email;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public List<User> GetAll()
    {
        using var conn = OpenConnection();

        const string sql = @"
SELECT id, name, email, phone_number
FROM users
ORDER BY id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        var users = new List<User>();
        while (reader.Read())
            users.Add(MapUser(reader));
        return users;
    }

    public User? Update(string email, User user)
    {
        using var conn = OpenConnection();

        const string sql = @"
UPDATE users
SET name = @name,
    phone_number = @phone
WHERE email = @email
RETURNING id, name, email, phone_number;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", user.Name);
        cmd.Parameters.AddWithValue("@phone", user.PhoneNumber);
        cmd.Parameters.AddWithValue("@email", email);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    public User? Delete(string email)
    {
        using var conn = OpenConnection();

        const string sql = @"
DELETE FROM users
WHERE email = @email
RETURNING id, name, email, phone_number;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@email", email);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapUser(reader) : null;
    }

    private static NpgsqlConnection OpenConnection()
    {
        var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        conn.Open();
        return conn;
    }

    private static User MapUser(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        Name = reader.GetString(1),
        Email = reader.GetString(2),
        PhoneNumber = reader.GetString(3)
    };
}
