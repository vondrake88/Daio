# Daio Construct

A cross-platform mobile and desktop application for **Daio SRL**, a Romanian construction-materials supplier. Built with .NET MAUI (client) and ASP.NET Core (backend), the app serves both customers browsing the catalog and staff managing orders, quotes, and content.

---

## Features

### Customer App
- Browse product categories and material catalog
- View product details and add to favorites
- Request price quotes
- Browse a photo gallery
- View active promotions and offers
- Send messages to staff
- Track own quote requests
- Built-in calculators: roof surface and sheet materials
- Account registration and login

### Admin / Staff Panel
- Dashboard overview
- Manage incoming messages and quote requests
- Manage product catalog (add/edit products)
- Manage gallery photos (upload/delete)
- Manage promotions
- View and manage customer accounts
- Manage staff accounts (Admin only)
- Send push notifications (Admin only)
- App settings (Admin only)

---

## Architecture

```
Daio/
├── Daio.csproj              # .NET MAUI cross-platform client (net10.0)
├── App.xaml                 # Application entry point
├── MauiProgram.cs           # Dependency injection setup
├── CustomerShell.xaml       # Bottom tab navigation for customers
├── AdminShell.xaml          # Flyout drawer navigation for staff/admin
│
├── Models/                  # Client-side model classes
├── ViewModels/
│   ├── Customer/            # 19 customer ViewModels
│   └── Admin/               # 14 admin ViewModels
├── Views/
│   ├── Customer/            # 16 customer pages
│   └── Admin/               # 15 admin pages (incl. StaffLoginPage)
├── Services/                # API client + 8 domain service interfaces/implementations
├── Converters/              # UI value converters
├── Resources/               # Fonts, images, icons, splash screen
└── Platforms/               # Android, iOS, macOS Catalyst, Windows specifics

Backend/DaioApi/
├── DaioApi.csproj           # ASP.NET Core 8 Web API (net8.0)
├── Program.cs               # Host configuration (EF Core, JWT, CORS, Swagger)
├── Controllers/             # 8 REST controllers
├── Data/
│   ├── AppDbContext.cs      # EF Core DbContext
│   └── Entities.cs          # Database entity classes + enums
├── Services/
│   └── TokenService.cs      # JWT generation
└── DTOs.cs                  # Request/response data transfer objects
```

---

## Tech Stack

| Layer | Technology |
|---|---|
| Client framework | .NET MAUI 10 |
| Client targets | Android, iOS, macOS Catalyst, Windows |
| Backend framework | ASP.NET Core 8 Web API |
| Database | PostgreSQL via Npgsql + EF Core 8 |
| Authentication | JWT Bearer tokens (BCrypt password hashing) |
| API documentation | Swagger / OpenAPI (Swashbuckle) |
| DI pattern | Microsoft.Extensions.DependencyInjection |
| MVVM | Plain `INotifyPropertyChanged` + `Command` (no CommunityToolkit) |

---

## User Roles

| Role | Access |
|---|---|
| **Guest** | Unauthenticated — browse catalog and gallery |
| **Customer** | Registered user — quotes, messages, favorites |
| **Staff** | Admin panel — messages, quotes, catalog, gallery, promotions |
| **Admin** | Full admin panel — all Staff features plus user management, push notifications, app settings |

---

## App Startup Flow

1. `App.xaml.cs` → `CreateWindow` sets `SplashPage` as the initial page.
2. `SplashPage` auto-navigates to `CustomerShell` after 2 seconds.
3. Staff/Admin login: `StaffLoginPage` replaces `Application.Current.MainPage` with `AdminShell`.

### Navigation Structure

**CustomerShell** — 5 bottom tabs:
`Acasă` · `Materiale` · `Galerie` · `Promoții` · `Contact`

Push-navigation pages: `LoginPage`, `RegisterPage`, `CategoryDetailPage`, `ProductDetailPage`, `QuoteRequestPage`, `PhotoFullscreenPage`, `SendMessagePage`, `MyRequestsPage`, `FavoritesPage`, `PromotionDetailPage`

**AdminShell** — flyout drawer with 10 items:
`Dashboard` · `Mesaje` · `Cereri Ofertă` · `Catalog` · `Galerie` · `Promoții` · `Clienți` (Admin) · `Personal` (Admin) · `Notificări Push` (Admin) · `Setări Aplicație` (Admin)

---

## Backend API

The REST API is served by `DaioApi` and exposes the following controllers:

| Controller | Responsibility |
|---|---|
| `AuthController` | Register, login, JWT issuance |
| `CategoriesController` | Product categories CRUD |
| `ProductsController` | Product catalog CRUD |
| `GalleryController` | Gallery photo management |
| `PromotionsController` | Promotions CRUD |
| `QuoteRequestsController` | Quote request lifecycle |
| `MessagesController` | Customer↔Staff messaging |
| `UsersController` | User and staff account management |

Swagger UI is available at `/swagger` when running in Development mode.

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (for the backend)
- PostgreSQL server
- Android / iOS emulator or physical device (for mobile targets)
- Visual Studio 2022+ or Rider with MAUI workload

### Backend Setup

```bash
cd Backend/DaioApi

# Configure connection string and JWT settings in appsettings.json
# "ConnectionStrings": { "Default": "Host=...;Database=daio;Username=...;Password=..." }
# "Jwt": { "Key": "...", "Issuer": "...", "Audience": "..." }

dotnet ef database update   # apply EF Core migrations
dotnet run
```

The API will start on `https://localhost:5001` by default.

### Client Setup

Update `Services/AppConfig.cs` with your backend base URL, then run:

```bash
# Android
dotnet build -f net10.0-android -t:Run

# Windows
dotnet build -f net10.0-windows10.0.19041.0 -t:Run
```

Or open `Daio.sln` in Visual Studio and select the target platform.

---

## Development Credentials (Mock / Seed Data)

| Email | Password | Role |
|---|---|---|
| `customer@test.com` | `password` | Customer |
| `staff@daio.ro` | `staff123` | Staff |
| `admin@daio.ro` | `admin123` | Admin |

---

## Brand

- Primary color: `#8B0000` (dark red)
- UI language: Romanian
