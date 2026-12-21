# DiabetesChatbot Backend

Backend C# / ASP.NET Core 10 organized with Clean Architecture, DDD and CQRS.

## Projects

- `DiabetesChatbot.Domain`: entities, enums and domain rules.
- `DiabetesChatbot.Application`: CQRS commands/queries and application contracts.
- `DiabetesChatbot.Infrastructure`: EF Core/PostgreSQL, repositories, JWT, password hashing and AI integration points.
- `DiabetesChatbot.Api`: HTTP API and authentication.

## Local requirements

- .NET 10 SDK
- PostgreSQL

## Configuration

Secrets are supplied through environment variables. ASP.NET Core maps `__` to `:` in configuration keys, so set these values before starting the API:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=diabetes_chatbot_clean;Username=postgres;Password=<your-password>"
$env:Jwt__Secret = "<a-long-random-secret-at-least-32-characters>"
```

To persist them for future PowerShell sessions on Windows, use `setx ConnectionStrings__DefaultConnection "..."` and `setx Jwt__Secret "..."`, then open a new terminal.

For Docker, CI/CD, or production, define the same two variables in the deployment environment. Environment variables override values in `appsettings.json` and `appsettings.{Environment}.json`.

## Run

```powershell
dotnet restore
dotnet build
dotnet run --project src/DiabetesChatbot.Api
```

Swagger is available in Development mode.

> Gemini + PDF/RAG is deliberately isolated behind `IAiChatService`. Replace `PlaceholderAiChatService` with the production implementation without changing the Application or Domain layers.
