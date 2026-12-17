# SmartHome (УмноЖилище)

Уеб приложение на **ASP.NET Core MVC** за управление на умен дом: стаи, устройства, категории, производители и история на поддръжката. Има табло с текущата консумация, роли за потребители и отделен администраторски панел.

Курсов проект за **ASP.NET Advanced @ SoftUni**. Това е надградена версия на проекта от ASP.NET Fundamentals.

---

## Функционалности

### Гост (без вход)
- Табло: брой стаи и устройства, включени устройства, текуща мощност (W), последно инсталирани устройства
- Разглеждане на устройства с **търсене** (име / сериен номер), **филтри** (стая, категория, състояние) и **страниране**
- Разглеждане на стаи и детайлите за всяко устройство с историята на поддръжката му

### Потребител (роля `User`)
- Регистрация, вход и изход (ASP.NET Core Identity)
- Добавяне и редакция на стаи и устройства
- Включване и изключване на устройство **без презареждане** (AJAX + Web API)
- Добавяне на записи за поддръжка. Всеки потребител може да изтрива само своите записи

### Администратор (роля `Administrator`)
- Всичко, което може потребителят, плюс изтриване на стаи и устройства
- **Area `Admin`**: управление на категории, производители и потребители
- Даване и отнемане на администраторски права (администраторът не може да махне собствените си права)

---

## Демо акаунти

Създават се автоматично при първото стартиране.

| Роля | Имейл | Парола |
|---|---|---|
| Administrator | `admin@smarthome.bg` | `Admin123` |
| User | `user@smarthome.bg` | `User1234` |

> Паролите са само за демонстрация и се намират в `appsettings.json` (секция `SeedUsers`).

---

## Технологии

- ASP.NET Core MVC (**.NET 10**), Razor (Layout, **partial views**, **sections**)
- **Entity Framework Core 8** + **Microsoft SQL Server** (LocalDB), Code First миграции
- **ASP.NET Core Identity** с роли
- MVC **Areas**, Web API контролер, JavaScript `fetch`
- Bootstrap 5 (адаптивен дизайн), Bootstrap Icons, jQuery Validation Unobtrusive
- **NUnit**, **Moq**, **EF Core InMemory**, coverlet + ReportGenerator

---

## Архитектура

Слоевете са разделени по отговорности. Контролерите са „тънки“ и само извикват услугите. Бизнес логиката и достъпът до данни са в слоя с услуги (зад интерфейси, регистрирани чрез **Dependency Injection**).


SmartHome.Web
├── Areas/Admin            – администраторски панел (Categories, Manufacturers, Users, Home)
│   ├── Controllers        – BaseAdminController ([Area] + [Authorize(Roles = Administrator)])
│   └── Views
├── Controllers            – Home, Devices, Rooms, MaintenanceLogs, Account
│   └── Api                – DevicesApiController (REST endpoint за AJAX)
├── Services               – бизнес логика (+ Interfaces, Mapping)
├── Data
│   ├── Entities           – модели на базата
│   ├── Configurations     – Fluent API, ограничения, seed (HasData)
│   └── Seeding            – роли, демо потребители, записи за поддръжка
├── ViewModels             – модели за изгледите и формите
├── Common                 – константи за валидация, съобщения, роли, резултати
├── Infrastructure         – собствени атрибути, разширения, Identity преводи
├── Migrations
└── Views                  – Razor изгледи и partial views

SmartHome.Tests            – unit тестове за всички услуги


### Модели (entities)

| Модел | Описание |
|---|---|
| `ApplicationUser` | Потребител (разширява `IdentityUser` с `DisplayName`) |
| `Room` | Стая (име, етаж, описание) |
| `Category` | Категория устройства с икона |
| `Manufacturer` | Производител (държава, уебсайт) |
| `Device` | Устройство: сериен номер, мощност, състояние; връзки към стая, категория, производител |
| `MaintenanceLog` | Запис за поддръжка на устройство: дата, цена, автор |

### Услуги

| Услуга | Отговорност |
|---|---|
| `DeviceService` | CRUD, търсене, филтриране, страниране, включване/изключване |
| `RoomService` | CRUD и статистика по стаи |
| `CategoryService`, `ManufacturerService` | CRUD със защита от изтриване, ако има свързани устройства |
| `DashboardService` | Обобщени данни за таблото |
| `MaintenanceLogService` | История на поддръжката, проверка на собственика при изтриване |
| `UserService` | Списък с потребители, даване и отнемане на ролята Administrator |

---

## Валидация

- **В браузъра:** jQuery Validation Unobtrusive + собствен атрибут `NotInFuture` с клиентски адаптер
- **На сървъра:** Data Annotations във view моделите + проверки в услугите (уникално име, уникален сериен номер, съществуващи връзки, валидна икона)
- **В базата:** `MaxLength`/`Required`, уникални индекси (име на стая/категория, сериен номер), `CHECK` ограничение (`Cost >= 0`), `Restrict` при изтриване на свързани записи
- Съобщенията за грешки (включително тези на Identity) са на български

## Сигурност

- **CSRF:** `[ValidateAntiForgeryToken]` на всички POST действия + глобален `AutoValidateAntiforgeryTokenAttribute`. AJAX заявките изпращат token-а в header `RequestVerificationToken`
- **XSS:** Razor автоматично escape-ва всички данни. Не се използва `Html.Raw`, а в JavaScript се използва `textContent`
- **SQL Injection:** само LINQ заявки през EF Core (с параметри)
- **Parameter tampering:** авторизация с роли на ниво контролер и действие; проверка на собственика при изтриване на записи за поддръжка; проверка, че избраните стая, категория, производител и устройство съществуват
- **Open redirect:** `Url.IsLocalUrl` и `LocalRedirect`
- Заключване на акаунта след 5 неуспешни опита за вход

## Обработка на грешки

- Собствена страница **404** (`UseStatusCodePagesWithReExecute`)
- Собствена страница **500** (`UseExceptionHandler` в Production)
- Страница **„Нямате достъп“** при липса на права

## Seed данни

- Чрез `HasData`: 6 стаи, 6 категории, 6 производители, 12 устройства
- При стартиране: ролите `User` и `Administrator`, двата демо акаунта и примерни записи за поддръжка
- Миграциите се прилагат автоматично при стартиране

---

## Тестове

- **NUnit** + **EF Core InMemory** (нова база за всеки тест, заредена със seed данните) + **Moq** (за `UserManager`)
- Покрити са всичките 7 услуги: успешни сценарии, гранични случаи и грешки
- **Покритие на редовете в `SmartHome.Web.Services`: 100%**

Пускане на тестовете и отчета за покритие:


dotnet test --collect:"XPlat Code Coverage"
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"SmartHome.Tests/TestResults/*/coverage.cobertura.xml" -targetdir:"coveragereport" -reporttypes:Html -classfilters:"+SmartHome.Web.Services.*"

## Снимки

### Табло
![Табло](docs/screenshots/dashboard.png)

### Устройства: търсене, филтри и страниране
![Устройства](docs/screenshots/devices-filter.png)

### Детайли за устройство и история на поддръжката
![Детайли за устройство](docs/screenshots/device-details.png)

### Валидация на формите
![Валидация](docs/screenshots/validation.png)

### Админ панел (Area Admin)
![Админ панел](docs/screenshots/admin-panel.png)

### Управление на потребители и роли
![Потребители](docs/screenshots/admin-users.png)

### Ограничен достъп и страница 404
| Нямате достъп | 404 |
|---|---|
| ![Нямате достъп](docs/screenshots/access-denied.png) | ![404](docs/screenshots/not-found.png) |


---

## Стартиране

**Изисквания:** .NET 10 SDK, SQL Server LocalDB (идва с Visual Studio).

1. Клонирай хранилището:
   ```
   git clone https://github.com/SaliDzhivgov/SmartHome.git
   cd SmartHome
   ```
2. Connection string-ът е в `SmartHome.Web/appsettings.json`:
   ```
   Server=(localdb)\mssqllocaldb;Database=SmartHomeDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True
   ```
   Ако използваш пълен SQL Server, смени `Server=` с името на своя сървър.
3. Стартирай:
   ```
   dotnet run --project SmartHome.Web
   ```
   или отвори `SmartHome.slnx` във Visual Studio и натисни **F5**. Базата, миграциите и примерните данни се създават автоматично.
4. Влез с някой от демо акаунтите по-горе.