# Todo App

A full-stack todo application with an ASP.NET Core API, React frontend, and SQLite database. The app focuses on core task-management behavior without adding authentication or multi-user account management.

## Current functionality

- Create todo tasks.
- View active tasks by default.
- Toggle completed tasks into the visible list.
- Mark tasks as complete.
- Reopen completed tasks.
- Clear all completed tasks.
- Persist tasks in a local SQLite database through the backend API.
- Expose an API endpoint for updating task text, even though the frontend does not currently include an edit flow.

## Project structure

```text
todo-app/
├── backend/
│   └── TodoApp.Api/       # ASP.NET Core Web API + EF Core + SQLite
├── frontend/              # Vite + React + TypeScript
├── .gitignore             # Source-control exclusions for generated/local files
└── README.md              # Project-level overview and setup
```

For implementation-specific details, see:

- [Frontend README](frontend/README.md)
- [Backend README](backend/README.md)

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) 18+
- npm

## Running the app

Run the API and frontend in separate terminals.

**Terminal 1: API**

```bash
cd backend/TodoApp.Api
dotnet run
```

The API runs at `http://localhost:5000`.

**Terminal 2: Frontend**

```bash
cd frontend
npm install
npm run dev
```

The frontend runs at `http://localhost:5173`. Open that URL in your browser. The Vite dev server proxies `/api` requests to `http://localhost:5000`.

If either app fails to start, check the frontend or backend README for area-specific notes.

## API summary

Base path: `/api/tasks`

| Method | Route | Description |
| ------ | ----- | ----------- |
| GET | `/api/tasks` | List active tasks. Use `?includeCompleted=true` to include completed tasks. |
| GET | `/api/tasks/{id}` | Get a single task by id. |
| POST | `/api/tasks` | Create a task. |
| PATCH | `/api/tasks/{id}` | Update task text. |
| POST | `/api/tasks/{id}/complete` | Mark a task as complete. |
| POST | `/api/tasks/{id}/reopen` | Reopen a completed task. |
| DELETE | `/api/tasks/completed` | Permanently delete all completed tasks. |

## Data storage

The app uses SQLite through Entity Framework Core. The database file, `todos.db`, is created in `backend/TodoApp.Api/` when the API starts and applies migrations.

The current task model stores:

- `Id`
- `Task`
- `CreatedAt`
- `UpdatedAt`
- `CompletedAt`

## Assumptions

This project was built to provide production-ready task functionality without introducing user login, access control, or account-specific data ownership.

Because the app runs locally and stores data in a local SQLite database, user identifiers and token-based authentication are intentionally out of scope for the current version. If this became a hosted application, tasks would need to be associated with users, and the API would need authentication and authorization so each user can only access their own records.

The goal was to deliver working functionality first. A few quality-of-life features were included, such as completed-task filtering and reopening tasks, but the app intentionally avoids expanding into every possible task-management feature before the core experience is stable.

## Scalability notes

The current architecture is appropriate for a local or small single-user app. For a larger or hosted version, the main scaling considerations would be:

- Replace local SQLite with a hosted database such as PostgreSQL, SQL Server, or another managed relational database.
- Add user accounts and task ownership fields.
- Add authentication, likely with bearer tokens or another session strategy.
- Add authorization checks to every task endpoint.
- Move configuration into environment-specific settings.
- Containerize the frontend and backend so the app can run consistently across local, test, and hosted environments.
- Add Kubernetes manifests or Helm charts if the app needs repeatable deployment into a cluster.
- Add automated tests around API behavior and key frontend workflows.
- Add validation rules as the task model grows beyond a single text field.

## Future additions

The following features would make the app more useful while building on the current structure:

- Priority system: allow tasks to be ranked as high, medium, low, or no priority.
- Date and time: allow a task to have a planned start date and/or time.
- Details: add a longer description field for extra context that does not fit in the task title.
- Update task flow: expose editing in the frontend so users can correct or refine an existing task without deleting and recreating it.
- Location: add an optional place where the task should be completed.
- Docker and Kubernetes setup: add Dockerfiles, a compose file for local multi-service runs, and Kubernetes manifests for reproducible environment setup and deployment.

The backend already has a `PATCH /api/tasks/{id}` endpoint for updating task text. A future edit flow could reuse that endpoint first, then expand it as priority, date/time, details, and location are added to the model.

## Troubleshooting

- If the frontend loads but tasks do not appear, confirm the API is running at `http://localhost:5000`.
- If API requests fail from the frontend, confirm the Vite proxy in `frontend/vite.config.ts` points to the same API URL.
- If the API fails on startup, confirm the .NET 8 SDK is installed and run `dotnet restore` from `backend/TodoApp.Api`.
- If the frontend fails on startup, run `npm install` from `frontend` before `npm run dev`.
