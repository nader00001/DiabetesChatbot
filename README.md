# Diabetes AI Assistant — AI assistant for diabetic patients

![CI](https://github.com/nader00001/diabetes-ai-assistant/actions/workflows/ci.yml/badge.svg)
![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-336791)
![Gemini](https://img.shields.io/badge/AI-Google%20Gemini-4285F4)

Web application (Angular 18 + ASP.NET Core API) that lets diabetic patients ask everyday questions (nutrition, treatment, glucose readings...) and get answers from an LLM that is aware of their medical profile. The API is built with **ASP.NET Core 10**, **Clean Architecture**, **DDD** and **CQRS**.

## ✨ Features

- **Local AI chat with Ollama (RAG)**: the question is matched against a medical knowledge base (`bge-m3` embeddings), then `qwen2.5:7b` answers from the matching entries only and cites their pages.
- **Redis cache** for the knowledge base embeddings. Patient questions are never cached, and the chatbot keeps working if Redis is down.
- **Google Gemini alternative**: the patient's profile (diabetes type, age, weight...) is injected into the prompt and the model answers with a strict JSON contract (answer, intention, confidence, emergency flag).
- **Emergency safety net**: a deterministic detector flags critical glucose values (`< 0.54 g/L`, `> 3 g/L`, mg/dL too) and red-flag symptoms, even if the model misses them. An emergency is never downgraded.
- **Conversation history** per patient, stored in PostgreSQL.
- **JWT authentication** with issuer/audience validation, role-based authorization (`Patient`, `Doctor`, `Admin`) and PBKDF2 password hashing (100k iterations, constant-time comparison).
- **Request validation** with FluentValidation in a MediatR pipeline behavior.
- **Consistent errors**: every failure is returned as RFC 7807 `ProblemDetails` (400 / 401 / 404 / 409 / 500).
- **Graceful degradation**: provider errors never crash a request, and a demo mode runs without any AI service.

## 📁 Repository

| Folder | Content |
|---|---|
| `chatbot-diabete-frontend` | Angular 18 patient space, served by nginx in Docker |
| `DiabetesChatbot.Backend` | ASP.NET Core API and xUnit tests |
| `docker-compose.yml` | Runs the site, the API, PostgreSQL and Redis together |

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
    Infra --> Redis[(Redis)]
    Infra --> AI[Ollama or Google Gemini]
```

| Project | Responsibility |
|---|---|
| `Domain` | Entities (`Patient`, `Conversation`, `Message`, `Treatment`), enums, invariants. No dependencies. |
| `Application` | CQRS commands/queries, validators, pipeline behaviors, ports (`IAiChatService`, repositories). |
| `Infrastructure` | EF Core + PostgreSQL, repositories, JWT, password hashing, Ollama and Gemini clients, Redis cache. |
| `Api` | Controllers, authentication, error handling, Swagger. |
| `tests/UnitTests` | xUnit tests for handlers, validators, AI parsing and the emergency detector. |

## 🔌 API

| Method | Endpoint | Auth | Description |
|---|---|---|---|
| `POST` | `/api/auth/register` | — | Create a patient account, returns a JWT |
| `POST` | `/api/auth/login` | — | Log in with phone + password |
| `POST` | `/api/chat` | Patient | Ask a question (`sessionId` optional to continue a conversation) |
| `GET` | `/api/auth/me` | Patient | Get the current patient's profile |
| `PUT` | `/api/auth/me` | Patient | Update the current patient's profile |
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
cp .env.example .env   # then set DB_PASSWORD and JWT_SECRET
docker compose up --build
```

Site: http://localhost:4200 — API: http://localhost:8080 — Swagger: http://localhost:8080/swagger

### Locally

Requirements: .NET 10 SDK, PostgreSQL, and [Ollama](https://ollama.com) for the default AI provider.

```bash
cd DiabetesChatbot.Backend

ollama pull qwen2.5:7b
ollama pull bge-m3

dotnet user-secrets --project src/DiabetesChatbot.Api set "Jwt:Secret" "a-long-random-secret-of-at-least-32-chars"
dotnet user-secrets --project src/DiabetesChatbot.Api set "Database:Username" "postgres"
dotnet user-secrets --project src/DiabetesChatbot.Api set "Database:Password" "your-password"
dotnet run --project src/DiabetesChatbot.Api
```

Then, in another terminal, start the site on http://localhost:4200:

```bash
cd chatbot-diabete-frontend
npm install
npm start
```

In Development, EF Core migrations are applied automatically at startup. The `medical_knowledge` table starts empty: until it is filled, Ollama answers with a fallback message.

### Configuration

No secret is stored in the repository. Docker reads them from `.env`; elsewhere, use environment variables (`Jwt:Secret` becomes `Jwt__Secret`) or user-secrets.

| Setting | Values |
|---|---|
| `Jwt:Secret` | **Required**, at least 32 characters |
| `Database:Host`, `Port`, `Name`, `Username`, `Password` | PostgreSQL connection. Username and password are **required** |
| `Ai:Provider` | `Ollama` (default), `Gemini`, `Demo` |
| `Gemini:ApiKey` | Key from https://aistudio.google.com. Empty: demo mode |
| `ConnectionStrings:Redis` | e.g. `localhost:6379,abortConnect=false`. Empty: in-memory cache |

### Tests

```bash
cd DiabetesChatbot.Backend
dotnet test
```

## ⚙️ CI/CD

GitHub Actions (`.github/workflows/ci.yml`) builds the API and the site, runs the xUnit tests, then builds both Docker images. On `master`/`main`, the images are published to `ghcr.io`.

## 🛣️ Roadmap

- Import medical PDF guidelines into the knowledge base, and store embeddings with pgvector
- Treatment management endpoints and medication reminders
- Integration tests with Testcontainers

## ⚠️ Disclaimer

Educational project. The assistant does not replace medical advice; in an emergency, call emergency services.
