# Event Monitoring System

Система моніторингу подій на основі бази даних часових рядів.

## Технології

- C# .NET 9
- ASP.NET Core Web API
- PostgreSQL
- TimescaleDB
- Neon Tech
- React
- Vite
- TypeScript
- Tailwind CSS
- Recharts

## Структура проєкту

```text
event-monitoring-system/
├── frontend/       # React + Vite + TypeScript
└── EventMonitoring/ # ASP.NET Core Web API
```

## Запуск backend

```bash
cd EventMonitoring/EventMonitoring.Api
dotnet restore
dotnet ef database update
dotnet run
```

## Запуск frontend

```bash
cd frontend
npm install
npm run dev
```

## Демо-користувач

```text
admin@example.com
Admin123!
```