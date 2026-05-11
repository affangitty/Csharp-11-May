# Design decisions

## 1) 3-tier layering (split into multiple projects)

**Decision**: Keep Presentation/Business/DataAccess as separate layers, and split them into separate projects in the solution.

**Why**:

- Still demonstrates separation of concerns and layering.
- Enforces boundaries more clearly than folders alone.
- Keeping the projects under `SimpleNotificationSystem/` groups the domain into a single “module” folder while preserving clean layer boundaries.

**Trade-off**:

- More projects means more files and references to manage for a small demo.

## 2) Manual dependency wiring (no DI container)

**Decision**: Construct dependencies directly in `Program.cs`.

**Why**:

- Fewer concepts for a learning repo.
- Dependencies remain explicit.

**Trade-off**:

- As the app grows, composition can get noisy. A DI container (Microsoft.Extensions.DependencyInjection) would scale better.

## 3) `INotificationSender` for channel implementations

**Decision**: Use an interface for notification senders and select implementation based on `NotificationType`.

**Why**:

- Demonstrates Strategy-style extensibility (add a new sender with minimal change).
- Keeps sender logic out of the business service.

**Trade-off**:

- The selection logic still lives in `NotificationService`. A more scalable approach would use a map/registry keyed by `NotificationType`.

## 4) PostgreSQL storage for notifications

**Decision**: `NotificationRepository` stores notifications in the `notifications` table in PostgreSQL.

**Why**:

- Data persists after the app exits.
- The data tier now demonstrates real database access.
- Notification rows can reference users through `user_id`.

**Trade-off**:

- Requires a running Postgres server and a valid connection string.

## 4b) PostgreSQL storage for users

**Decision**: `UserRepository` stores users in the `users` table in PostgreSQL. The database uses a generated numeric `id`, while email remains unique and is still used by the CLI for lookup.

**Why**:

- Email is easy to type/search in a CLI and acts as a natural unique key for a demo.
- A generated numeric `id` is safer for relationships between tables.
- `notifications.user_id` can reference `users.id` with a foreign key.

**Trade-off**:

- The CLI still asks for email when selecting users because it is easier to enter than an internal database id.

## 4c) Join queries for cross-table details

**Decision**: When reading notification details that also need recipient data, `NotificationRepository` uses an `INNER JOIN` between `notifications` and `users`.

**Why**:

- Notification rows only store `user_id`, avoiding duplicated user details in the database.
- The CLI can still display recipient name, email, and phone number with the notification.
- This satisfies the requirement to use JOIN queries when details from two tables are needed.

**Trade-off**:

- Read queries are slightly more complex than single-table selects.

## 5) Simple validation rules

**Decision**: Validate message and user contact info in `NotificationService`.

**Why**:

- Centralizes business rules in one place (single source of truth).
- Prevents invalid states from being “sent” or saved.

**Trade-off**:

- Validation is simplified (email via `MailAddress`, phone as digit count heuristic). Production code would use stricter rules and better localization/format handling.

## 6) Adding WhatsApp as a third channel

**Decision**: Add `NotificationType.WhatsApp` and implement `WhatsAppNotificationSender`.

**Why**:

- Demonstrates how the `INotificationSender` abstraction scales beyond Email/SMS.
- Keeps the “send” mechanism consistent (console simulation) while extending the domain.

**Trade-off**:

- Channel selection is still a `switch` in `NotificationService`. For many channels, a registry/dictionary is a cleaner approach.

