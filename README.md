# Support Ticket AI

A simple ASP.NET Core Web API that uses Google Gemini AI to analyze customer support tickets and store them in SQL Server.

## Tech Stack

- ASP.NET Core Web API (.NET 8)
- Entity Framework Core
- SQL Server
- Google Gemini API
- Swagger

## AI Tool Used

This project uses **Google Gemini** to:
- Predict ticket category
- Detect sentiment
- Generate tags
- Suggest a reply
- Detect abusive messages

Business rules like priority assignment are handled in the backend.

## How to Run

1. Clone the repository.

```bash
git clone <repository-url>
```

2. Open the project.

3. Update `appsettings.json` with:
    - SQL Server connection string
    - Gemini API key

4. Run database migrations.

```bash
dotnet ef database update
```

5. Start the project.

```bash
dotnet run
```

6. Open Swagger and test the APIs.

```
https://localhost:<port>/swagger
```

## Available APIs

- `POST /api/Ticket`
- `GET /api/Ticket`
- `GET /api/Ticket/{id}`
- `POST /api/Ticket/{id}/feedback`