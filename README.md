# Diabetes AI Assistant — AI assistant for diabetic patients

![CI](https://github.com/nader00001/diabetes-ai-assistant/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-336791)
![Gemini](https://img.shields.io/badge/AI-Google%20Gemini-4285F4)

REST API that lets diabetic patients ask everyday questions (nutrition, treatment, glucose readings...) and get answers from an LLM that is aware of their medical profile. Built with **ASP.NET Core 10**, **Clean Architecture**, **DDD** and **CQRS**.

## ✨ Features

- **AI chat with Google Gemini**: the patient's profile (diabetes type, age, weight...) is injected into the prompt and the model answers with a strict JSON contract (answer, intention, confidence, emergency flag).
- **Emergency safety net**: a deterministic detector flags critical glucose values (`< 0.54 g/L`, `> 3 g/L`, mg/dL too) and red-flag symptoms, even if the model misses them. An emergency is never downgraded.
- **Conversation history** per patient, stored in PostgreSQL.
- **JWT authentication** with issuer/audience validation, role-based authorization (`Patient`, `Doctor`, `Admin`) and PBKDF2 password hashing (100k iterations, constant-time comparison).
- **Request validation** with FluentValidation in a MediatR pipeline behavior.
- **Consistent errors**: every failure is returned as RFC 7807 `ProblemDetails` (400 / 401 / 404 / 409 / 500).
- **Graceful degradation**: works offline with a placeholder AI when no API key is set; provider errors never crash a request.

## 🏗️ Architecture

```mermaid
flowchart LR
    Client[Angular / mobile client] -->|HTTP + JWT| Api
    subgraph Api[DiabetesChatbot.Api]
        Controllers --> ExceptionHandler[GlobalExceptionHandler]
    end
    Api -->|MediatR| App
    subgraph App[DiabetesChatbot.Application]
        Commands & Queries --> Validation[ValidationBehavior]
        Commands --> Emergency[EmergencyDetector]
    end
    App --> Domain[DiabetesChatbot.Domain<br/>Entities · Enums · Rules]
    Infra[DiabetesChatbot.Infrastructure] -.implements ports.-> App
    Infra --> PG[(PostgreSQL)]
    Infra --> Gemini[Google Gemini API]
```

| Project | Responsibility |
|---|---|
| `Domain` | Entities (`Patient`, `Conversation`, `Message`, `Treatment`), enums, invariants. No dependencies. |
| `Application` | CQRS commands/queries, validators, pipeline behaviors, ports (`IAiChatService`, repositories). |
| `Infrastructure` | EF Core + PostgreSQL, repositories, JWT, password hashing, Gemini client. |
| `Api` | Controllers, authentication, error handling, Swagger. |
| `tests/UnitTests` | xUnit tests for handlers, validators, AI parsing and the emergency detector. |

## 🔌 API

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | — | Create a patient account, returns a JWT |
| `POST` | `/api/auth/login` | — | Log in with phone + password |
| `POST` | `/api/chat` | Patient | Ask a question (`sessionId` optional to continue a conversation) |
| `GET` | `/api/chat/history` | Patient | Conversation history |
| `GET` | `/api/patients` | Doctor / Admin | List patients |
| `GET` | `/api/health` | — | Health check |

Example:

```http
POST /api/chat
Authorization: Bearer <token>
Content-Type: application/json

{ "question": "Ma glycémie est à 0,5 g/l et je tremble, que faire ?" }
```

```json
{
  "sessionId": "8f0c...",
  "reponse": "Prenez immédiatement 15 g de sucre rapide puis recontrôlez votre glycémie dans 15 minutes...",
  "intention": "hypoglycemie",
  "categories": ["urgence", "traitement"],
  "confiance": 0.93,
  "emergency": true,
  "sources": ["Google Gemini"],
  "timestamp": "2026-12-19T10:00:00Z"
}
```

## 🚀 Getting started

### With Docker (recommended)

```bash
# optional: real AI answers (free key from https://aistudio.google.com)
export GEMINI_API_KEY=your-key

docker compose up --build
```

API: http://localhost:8080 — Swagger: http://localhost:8080/swagger

### Locally

Requirements: .NET 10 SDK, PostgreSQL.

```bash
dotnet user-secrets --project src/DiabetesChatbot.Api set "Jwt:Secret" "a-long-random-secret-of-at-least-32-chars"
dotnet user-secrets --project src/DiabetesChatbot.Api set "Gemini:ApiKey" "your-key"   # optional

dotnet run --project src/DiabetesChatbot.Api
```

The database schema is created automatically in Development.

### Tests

```bash
dotnet test
```

## 🛣️ Roadmap

- RAG over medical PDF guidelines (embeddings + vector search) behind the existing `IAiChatService` port
- Treatment management endpoints and medication reminders
- EF Core migrations and integration tests with Testcontainers

## ⚠️ Disclaimer

Educational project. The assistant does not replace medical advice; in an emergency, call emergency services.
