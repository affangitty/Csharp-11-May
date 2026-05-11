using Npgsql;
using SimpleNotificationSystem.Models;

namespace SimpleNotificationSystem.DataAccessLayer;

public class NotificationRepository
{
    public Notification Save(Notification notification)
    {
        using var conn = OpenConnection();

        const string sql = @"
INSERT INTO notifications (user_id, type, message, sent_date)
VALUES (@user_id, @type, @message, @sent_date)
RETURNING id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@user_id", notification.UserId);
        cmd.Parameters.AddWithValue("@type", (int)notification.Type);
        cmd.Parameters.AddWithValue("@message", notification.Message);
        cmd.Parameters.AddWithValue("@sent_date", notification.SentDate);

        notification.Id = Convert.ToInt32(cmd.ExecuteScalar());
        return notification;
    }

    public IReadOnlyList<Notification> GetAll()
    {
        using var conn = OpenConnection();

        // JOIN: recipient details come from the users table.
        const string sql = @"
            SELECT n.id, n.user_id, n.type, n.message, n.sent_date,
                u.name, u.email, u.phone_number
            FROM notifications n
            INNER JOIN users u ON u.id = n.user_id
            ORDER BY n.id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        var list = new List<Notification>();
        while (reader.Read())
            list.Add(MapNotification(reader));
        return list.AsReadOnly();
    }

    public Notification? GetById(int id)
    {
        using var conn = OpenConnection();

        // JOIN: recipient details come from the users table.
        const string sql = @"
            SELECT n.id, n.user_id, n.type, n.message, n.sent_date,
                u.name, u.email, u.phone_number
            FROM notifications n
            INNER JOIN users u ON u.id = n.user_id
            WHERE n.id = @id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapNotification(reader) : null;
    }

    public List<int> GetIds()
    {
        using var conn = OpenConnection();

        const string sql = "SELECT id FROM notifications ORDER BY id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        using var reader = cmd.ExecuteReader();

        var ids = new List<int>();
        while (reader.Read())
            ids.Add(reader.GetInt32(0));
        return ids;
    }

    public Notification? Update(int id, Notification updated)
    {
        using var conn = OpenConnection();

        const string sql = @"
UPDATE notifications
SET message = @message
WHERE id = @id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@message", updated.Message);
        cmd.Parameters.AddWithValue("@id", id);

        var rows = cmd.ExecuteNonQuery();
        if (rows == 0) return null;

        // Re-read via JOIN so the caller gets recipient info too.
        return GetById(id);
    }

    public Notification? Delete(int id)
    {
        // Capture the full row via JOIN before deleting,
        // so we can return a populated object to the caller.
        var existing = GetById(id);
        if (existing is null) return null;

        using var conn = OpenConnection();
        const string sql = "DELETE FROM notifications WHERE id = @id;";

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();

        return existing;
    }

    private static NpgsqlConnection OpenConnection()
    {
        var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        conn.Open();
        return conn;
    }

    private static Notification MapNotification(NpgsqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        UserId = reader.GetInt32(1),
        Type = (NotificationType)reader.GetInt32(2),
        Message = reader.GetString(3),
        SentDate = reader.GetDateTime(4),
        RecipientName = reader.GetString(5),
        RecipientEmail = reader.GetString(6),
        RecipientPhoneNumber = reader.GetString(7)
    };
}
