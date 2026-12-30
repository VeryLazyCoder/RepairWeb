# RepairWeb

Учебный pet-проект на **ASP.NET Core 8.0 (Razor Pages)** — веб-приложение для управления заявками на ремонт оборудования с разделением прав между клиентами, исполнителями (мастерами) и администраторами. Создавался в процессе изучения ASP.NET Core, Razor Pages, ASP.NET Core Identity, Policy-based авторизации, Entity Framework Core и Web API.

## Функционал

### Общее
- Регистрация по логину и паролю с выбором роли (`клиент`, `исполнитель`, `подать заявку в администраторы`).
- Вход, выход и редактирование профиля (`Manage`) с загрузкой аватара пользователя (поддерживаются `jpg`, `jpeg`, `png`, `webp`, `gif` до 5 МБ).
- Автоматическое перенаправление на рабочий раздел по роли пользователя.

### Клиент
- Создание заявок на ремонт (оборудование, серийный номер, описание проблемы).
- Просмотр списка и детальной карточки своих заявок (статус, назначенный мастер с аватаром и средним рейтингом, комментарий мастера).
- Редактирование и удаление собственных заявок.
- Уведомления на аватарке о смене статуса заявки с отметкой прочитанных через API (`POST /api/Notification/MarkAsRead/{id}`).
- Оценка (1–10 звёзд) и отзыв по завершённым заявкам с автоматическим пересчётом среднего рейтинга мастера.

### Исполнитель (мастер)
- Просмотр назначенных активных заявок.
- Обновление статуса заявки (`В обработке`, `Ремонтируется`, `Ждём нужных запчастей`, `Требуется оплата`, `Заявка закрыта`) и комментария с автоматическим созданием уведомления для клиента.
- Завершение ремонта и заполнение итогового отчёта (стоимость, комментарий, автоматический расчёт затраченного времени).

### Администратор
- Просмотр нераспределённых заявок и назначение исполнителей (с отображением аватара и среднего рейтинга).
- Просмотр итоговых отчётов по выполненным ремонтам (клиент, мастер, описание проблемы, комментарий, стоимость, дата и затраченное время).
- В бэкенде также предусмотрены обработка заявок кандидатов в администраторы (`AdminCandidate`) и заготовка страницы просмотра отзывов.

## Стек технологий

- C# / .NET 8.0
- ASP.NET Core Razor Pages + Web API
- ASP.NET Core Identity (Claims & Policies, кастомный `ApplicationUser`)
- Entity Framework Core 8 (SQL Server, Fluent API конфигурации, миграции)
- Bootstrap 5, Font Awesome, jQuery Validation

## Структура проекта

- `RepairWeb/Program.cs` — точка входа, DI сервисов, настройка Identity, политик авторизации и HTTP-пайплайна.
- `RepairWeb/Areas/Identity/` — страницы регистрации, входа и управления профилем (с загрузкой аватара).
- `RepairWeb/Authorization/` — константы Claims (`UserRole`, `AdminCandidate`) и Policies (`IsClient`, `IsExecutor`, `IsAdmin`).
- `RepairWeb/Controllers/` — API-контроллер уведомлений (`NotificationController`).
- `RepairWeb/Data/Entities/` — сущности БД (`Request`, `Report`, `Executor`, `Notification`, `Review`).
- `RepairWeb/Data/Configurations/` — конфигурации EF Core Fluent API.
- `RepairWeb/Data/Models/` — view-модели и константы статусов (`RequestStatus`).
- `RepairWeb/Data/Services/` — сервисы бизнес-логики (`RequestService`, `ExecutorRequestService`, `ReportService`, `NotificationService`, `ReviewService`).
- `RepairWeb/Data/Migrations/` — миграции схемы базы данных.
- `RepairWeb/Pages/` — Razor Pages для клиентов (`Client/`, `Repair/Client`), исполнителей (`Executor/`, `Repair/Executor`), администраторов (`Repair/Admin`, `admin/`) и общие компоненты (`Shared/`).

## Локальный запуск

### Требования

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (SQLEXPRESS или LocalDB)

### Шаги

1. При необходимости обновите строку подключения `ConnectionStrings:DefaultConnection` в `RepairWeb/appsettings.json` (или задайте её через User Secrets). По умолчанию используется:
   ```text
   Server=.\sqlexpress;Database=RepairWeb;Trusted_Connection=True;TrustServerCertificate=True;
   ```
   Для SQL Server LocalDB можно заменить сервер на `(localdb)\mssqllocaldb`.
2. Примените миграции базы данных:
   ```bash
   dotnet ef database update --project RepairWeb
   ```
3. Запустите приложение:
   ```bash
   dotnet run --project RepairWeb
   ```
4. Откройте адрес, указанный в консоли (по умолчанию `http://localhost:5170` или `https://localhost:7113`).

### Назначение первого администратора

Регистрация в администраторы реализована через заявку (`AdminCandidate`), которую одобряет действующий администратор. Для первого администратора после регистрации пользователя нужно вручную добавить запись в таблицу `AspNetUserClaims`:
- `UserId` — идентификатор созданного пользователя из `AspNetUsers`,
- `ClaimType` — `UserRole`,
- `ClaimValue` — `admin`.
