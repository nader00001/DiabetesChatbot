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

## Run

```powershell
dotnet restore
dotnet build
dotnet run --project src/DiabetesChatbot.Api
```

Swagger is available in Development mode.

> Gemini + PDF/RAG is deliberately isolated behind `IAiChatService`. Replace `PlaceholderAiChatService` with the production implementation without changing the Application or Domain layers.
