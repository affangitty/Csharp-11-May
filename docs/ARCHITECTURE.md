# Architecture overview

## High-level flow

1. **Presentation** gathers inputs for **User CRUD**, **Notification CRUD**, and “create + send notification”.
2. **BusinessLayer** validates inputs, builds a `Notification`, chooses the correct sender, and persists the notification.
3. **Notification sender** prints a simulated “send” action to the console.
4. **Repositories** store users + notifications in PostgreSQL so the CLI can query/update/delete persistent data.

## Components

### Presentation

- `SimpleNotificationSystem/Presentation/Program.cs`
- Owns the console menu, input loops, and printing (including CRUD menus).

**Important boundary**: the CLI should not embed rules like “SMS <= 160 chars” or “email must be valid”; those belong in the business layer.

### Business layer

- `SimpleNotificationSystem/BusinessLayer/NotificationService.cs`

Responsibilities:

- validate message and recipient data
- build a `Notification` domain object
- select an `INotificationSender` based on `NotificationType`
- persist the `Notification` via `NotificationRepository`

### Data access layer

- `SimpleNotificationSystem/DataAccessLayer/DatabaseConfig.cs`
- `SimpleNotificationSystem/DataAccessLayer/DatabaseInitializer.cs`
- `SimpleNotificationSystem/DataAccessLayer/NotificationRepository.cs`
- `SimpleNotificationSystem/DataAccessLayer/UserRepository.cs`

Responsibilities:

- **DatabaseConfig**: central Postgres connection string configuration
- **DatabaseInitializer**: creates the `users` and `notifications` tables if needed
- **UserRepository**: Postgres-backed user CRUD operations
- **NotificationRepository**: Postgres-backed notification CRUD operations and Id listing

The database schema uses two tables:

```sql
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
);
```

When notification data needs recipient details, `NotificationRepository` uses a JOIN:

```sql
SELECT n.id, n.user_id, n.type, n.message, n.sent_date,
       u.name, u.email, u.phone_number
FROM notifications n
INNER JOIN users u ON u.id = n.user_id;
```

### Notification senders

- `SimpleNotificationSystem/Interfaces/INotificationSender.cs`
- `SimpleNotificationSystem/NotificationSenders/EmailNotificationSender.cs`
- `SimpleNotificationSystem/NotificationSenders/SmsNotificationSender.cs`
- `SimpleNotificationSystem/NotificationSenders/WhatsAppNotificationSender.cs`

Senders are responsible for the channel-specific sending mechanism (simulated with `Console.WriteLine`).

