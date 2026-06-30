# Todo App Backend

The backend is an ASP.NET Core Web API that stores todo tasks in SQLite through Entity Framework Core.

Project-level goals, assumptions, scalability notes, and future feature ideas live in the [root README](../README.md).

## Responsibilities

- Create tasks.
- List active tasks or include completed tasks.
- Fetch a task by id.
- Update task text.
- Mark tasks complete.
- Reopen completed tasks.
- Delete completed tasks.
- Apply EF Core migrations on startup.

## Prerequisites

- .NET 8 SDK

## Run

```bash
cd TodoApp.Api
dotnet run
```

The API runs at `http://localhost:5000`.

## Data storage

SQLite is configured with this connection string:

```json
"DefaultConnection": "Data Source=todos.db"
```

The `todos.db` file is created in `backend/TodoApp.Api/` when the API starts and applies migrations.

## API endpoints

Base path: `/api/tasks`

| Method | Route | Description |
| ------ | ----- | ----------- |
| GET | `/api/tasks` | List active tasks. Use `?includeCompleted=true` to include completed tasks. |
| GET | `/api/tasks/{id}` | Get one task by id. |
| POST | `/api/tasks` | Create a task with `{ "task": "..." }`. |
| PATCH | `/api/tasks/{id}` | Update task text with `{ "task": "..." }`. |
| POST | `/api/tasks/{id}/complete` | Mark a task complete. |
| POST | `/api/tasks/{id}/reopen` | Reopen a completed task. |
| DELETE | `/api/tasks/completed` | Permanently delete completed tasks. |

## Task model

| Field | Purpose |
| ----- | ------- |
| `Id` | Primary key. |
| `Task` | Task text. |
| `CreatedAt` | UTC creation timestamp. |
| `UpdatedAt` | UTC last update timestamp. |
| `CompletedAt` | UTC completion timestamp, or `null` when active. |

## Troubleshooting

- If packages are missing, run `dotnet restore` from `backend/TodoApp.Api`.
- If the frontend cannot reach the API, confirm the API is running at `http://localhost:5000`.
- If the database shape changes, add an EF Core migration before running the updated app.
