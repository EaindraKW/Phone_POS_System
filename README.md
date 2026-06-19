# Phone POS System

A Phone Point-of-Sale system with a .NET 8 Web API backend and Angular 22 frontend.

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 18+](https://nodejs.org/) and npm
- SQL Server (Express or higher)

## Backend Setup (PhonePos.Api)

1. Update `appsettings.Development.json` with your SQL Server connection string and JWT key.

2. Run the API (auto-migration applies on startup):

```powershell
cd PhonePos.Api
dotnet restore
dotnet run
```

The API starts on `https://localhost:5100`. Swagger UI is at `/swagger`.

## Frontend Setup (PhonePosWebApp)

1. Install dependencies:

```powershell
cd PhonePosWebApp
npm install
```

2. Start the dev server:

```powershell
npm start
```

The app opens at `http://localhost:4200`. API calls are proxied to the backend via `proxy.conf.json`.

## API Endpoints

| Method | Route          | Auth  | Description         |
|--------|----------------|-------|---------------------|
| POST   | /api/auth/register | None | Register a user     |
| POST   | /api/auth/login    | None | Login, get JWT      |
| POST   | /api/sales         | JWT   | Create a sale       |
| GET    | /api/sales/daily   | JWT   | Daily sales report  |
| GET    | /api/sales/monthly | JWT   | Monthly sales report|
| GET    | /api/phones        | None  | List phone models   |

## Database

The app uses EF Core with SQL Server. The database (`PhonePosDb`) and tables are created automatically on startup via migration.