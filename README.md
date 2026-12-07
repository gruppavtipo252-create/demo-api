# Demo API — учебный сервис задач на ASP.NET Core (DevOps, ВКТУ)

Учебный сервис задач на ASP.NET Core (.NET 10): проекты, задачи, смена статусов,
статистика проекта. Хранилище — в памяти процесса или PostgreSQL.

## Эндпоинты

| Метод | Маршрут | Назначение |
|-------|---------|------------|
| GET | /api/projects | список проектов |
| POST | /api/projects | создать проект |
| GET | /api/projects/{id} | проект по id |
| GET | /api/projects/{id}/stats | статистика задач проекта |
| PUT | /api/projects/{id} | переименовать проект: 200, пустое имя 400, нет проекта 404, имя занято 409 |
| GET/POST | /api/tasks | задачи (фильтр ?projectId=, ?status=) |
| PATCH | /api/tasks/{id}/status | смена статуса Todo → InProgress → Done |
| GET | /health/live, /health/ready | проверки живости и готовности |

## Запуск из Visual Studio

Откройте `DemoApi.slnx` и запустите профиль `http` — сервис слушает
`http://localhost:18084` (порт 8080 на учебном компьютере занят). В режиме Development
используется PostgreSQL из `compose.yaml` (`Storage=Postgres`, порт БД 35441);
для работы без БД задайте `Storage=InMemory`.

## Запуск всего стенда

```powershell
Copy-Item .env.example .env
docker compose up -d --build --wait
```

## Конфигурация

| Переменная | Назначение | Учебное значение |
|---|---|---|
| API_PORT | порт API на хосте | 18084 |
| DB_PORT | порт PostgreSQL на хосте | 35441 |
| DB_PASSWORD | пароль учебной БД | demo |

Файл `.env` с личными значениями в Git не попадает (строка `.env` в `.gitignore`).

## Тесты

```powershell
dotnet test DemoApi.slnx
```
