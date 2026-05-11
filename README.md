# Csharp-11-May

A small **.NET console app** demonstrating a **3-tier design** with **CRUD + notifications** (Email/SMS/WhatsApp), organized as a **multi-project solution**. The data access layer now stores users and notifications in **PostgreSQL**.

## What this repo contains

- **Solution**: `Csharp-11-May.sln`
- **Projects**:
  - `SimpleNotificationSystem/Presentation/` (console entry point)
  - `SimpleNotificationSystem/BusinessLayer/`
  - `SimpleNotificationSystem/DataAccessLayer/`
  - `SimpleNotificationSystem/NotificationSenders/`
  - `SimpleNotificationSystem/Interfaces/`
  - `SimpleNotificationSystem/Models/`

## How to run

Create the Postgres database once:

```bash
psql -U postgres -c "CREATE DATABASE notification_db;"
```

Update the connection string in `SimpleNotificationSystem/DataAccessLayer/DatabaseConfig.cs`, or set the `NOTIFICATION_DB` environment variable:

```bash
export NOTIFICATION_DB="Host=localhost;Port=5432;Database=notification_db;Username=postgres;Password=YOUR_PASSWORD"
```

From the repo root:

```bash
dotnet run --project SimpleNotificationSystem/Presentation
```

On startup, the app automatically creates the required tables if they do not already exist:

- `users`
- `notifications`

You’ll get a menu-driven CLI to:

- manage users (create/view/update/delete)
- create + send notifications (Email/SMS/WhatsApp)
- manage notifications (view/update/delete)

## Architecture (and why)

The project demonstrates separation of concerns while still being small and runnable as a single console app.

### 3 tiers (plus shared projects)

Solution structure:

- **Presentation** (`SimpleNotificationSystem/Presentation/Program.cs`): CLI, input/output, menu flow
- **BusinessLayer** (`SimpleNotificationSystem/BusinessLayer/NotificationService.cs`): rules + orchestration
- **DataAccessLayer**:
  - `SimpleNotificationSystem/DataAccessLayer/DatabaseConfig.cs`: Postgres connection string
  - `SimpleNotificationSystem/DataAccessLayer/DatabaseInitializer.cs`: creates required tables
  - `SimpleNotificationSystem/DataAccessLayer/UserRepository.cs`: Postgres-backed user CRUD
  - `SimpleNotificationSystem/DataAccessLayer/NotificationRepository.cs`: Postgres-backed notification CRUD
- **NotificationSenders** (`SimpleNotificationSystem/NotificationSenders/`*): channel implementations (Email/SMS/WhatsApp)
- **Models** (`SimpleNotificationSystem/Models/`*): domain models / enums
- **Interfaces** (`SimpleNotificationSystem/Interfaces/`*): abstractions (e.g., `INotificationSender`)

**Why this split?**

- Keeps the **UI** from owning business rules (validation, channel selection).
- Makes it easy to **swap senders** or persistence without rewriting the CLI.
- Mirrors common enterprise layering in a minimal, learnable form.

### Pluggable notification channels (Strategy pattern)

Senders implement `INotificationSender`:

- `EmailNotificationSender`
- `SmsNotificationSender`
- `WhatsAppNotificationSender`

`NotificationService` selects the sender based on `NotificationType`.

**Why this approach?**

- Avoids `if/else` logic spread across the app.
- New channels (e.g., WhatsApp/Push) can be added with a new class implementing `INotificationSender`.

### Dependency wiring (manual, not a DI container)

The CLI constructs:

- `UserRepository`
- `NotificationRepository`
- `NotificationService(notificationRepo, emailSender, smsSender, whatsAppSender)`

**Why manual wiring?**

- For a small console demo, it’s easier to understand than introducing a DI framework.
- The dependencies are still explicit and test-friendly.

### Persistence choice (PostgreSQL)

Repositories store data in Postgres:

- `users`: stores user details with generated `id`
- `notifications`: stores notification details with generated `id` and `user_id` foreign key

**Why PostgreSQL?**

- Data persists after the app exits.
- The data tier demonstrates real database access while the business and presentation layers stay mostly unchanged.
- Notifications can be joined with users to show recipient details.

When notification details need user information, `NotificationRepository` uses an `INNER JOIN` between `notifications` and `users`.

## Business rules captured

Implemented in `NotificationService`:

- **Message**: required, trimmed, at least 5 chars
- **SMS length**: max 160 characters
- **Email channel**: requires a valid email address
- **SMS/WhatsApp channel**: requires a phone number with 10–15 digits (simple heuristic)

## Extension points

- **Add a new channel**:
  - add a new `NotificationType` value
  - create a new `INotificationSender` implementation
  - wire it in `Program.cs` and `NotificationService`
- **Replace persistence**:
  - change `UserRepository` / `NotificationRepository` to store to file/DB and keep their APIs compatible

## Design decision notes

See:

- `docs/DECISIONS.md`
- `docs/ARCHITECTURE.md`

