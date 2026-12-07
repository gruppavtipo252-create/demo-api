# demo-api

Учебный сервис задач на ASP.NET Core (.NET 10): проекты, задачи, смена статусов,
статистика проекта. Хранилище — в памяти процесса или PostgreSQL.

## Эндпоинты

| Метод | Маршрут | Назначение |
|-------|---------|------------|
| GET | /api/projects | список проектов |
| POST | /api/projects | создать проект |
| GET | /api/projects/{id} | проект по id |
| GET | /api/projects/{id}/stats | статистика задач проекта |
| GET/POST | /api/tasks | задачи (фильтр ?projectId=, ?status=) |
| PATCH | /api/tasks/{id}/status | смена статуса Todo → InProgress → Done |
| GET | /health/live, /health/ready | проверки живости и готовности |

## Запуск из Visual Studio

Откройте `DemoApi.slnx` и запустите профиль `http`.

## Запуск всего стенда

```powershell
Copy-Item .env.example .env
docker compose up -d --build --wait
```

## Тесты

```powershell
dotnet test DemoApi.slnx
```
