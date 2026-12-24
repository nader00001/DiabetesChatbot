# ---------- build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first to take advantage of Docker layer caching.
COPY DiabetesChatbot.sln ./
COPY src/DiabetesChatbot.Domain/DiabetesChatbot.Domain.csproj src/DiabetesChatbot.Domain/
COPY src/DiabetesChatbot.Application/DiabetesChatbot.Application.csproj src/DiabetesChatbot.Application/
COPY src/DiabetesChatbot.Infrastructure/DiabetesChatbot.Infrastructure.csproj src/DiabetesChatbot.Infrastructure/
COPY src/DiabetesChatbot.Api/DiabetesChatbot.Api.csproj src/DiabetesChatbot.Api/
RUN dotnet restore src/DiabetesChatbot.Api/DiabetesChatbot.Api.csproj

COPY src/ src/
RUN dotnet publish src/DiabetesChatbot.Api/DiabetesChatbot.Api.csproj -c Release -o /app --no-restore

# ---------- runtime ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "DiabetesChatbot.Api.dll"]
