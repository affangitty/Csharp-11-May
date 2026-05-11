using Npgsql;

namespace SimpleNotificationSystem.DataAccessLayer;

public static class DatabaseInitializer
{
    public static void EnsureCreated()
    {
        const string sql = @"
CREATE TABLE IF NOT EXISTS users (
    id           SERIAL       PRIMARY KEY,
    name         VARCHAR(200) NOT NULL,
    email        VARCHAR(200) NOT NULL UNIQUE,
    phone_number VARCHAR(50)  NOT NULL
);

CREATE TABLE IF NOT EXISTS notifications (
    id        SERIAL    PRIMARY KEY,
    user_id   INT       NOT NULL REFERENCES users(id) ON DELETE CASCADE,
    type      INT       NOT NULL,
    message   TEXT      NOT NULL,
    sent_date TIMESTAMP NOT NULL
);";

        using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
        conn.Open();

        using var cmd = new NpgsqlCommand(sql, conn);
        cmd.ExecuteNonQuery();
    }
}
