# Todo App Frontend

The frontend is a Vite, React, and TypeScript app for interacting with the todo API.

Project-level goals, assumptions, scalability notes, and future feature ideas live in the [root README](../README.md).

## Responsibilities

- Display active tasks.
- Optionally show completed tasks.
- Create new tasks.
- Mark tasks complete.
- Reopen completed tasks.
- Clear all completed tasks.
- Call the backend through `/api` routes proxied by Vite.

## Prerequisites

- Node.js 18+
- npm
- Backend API running at `http://localhost:5000`

## Setup

```bash
npm install
```

## Run

```bash
npm run dev
```

The frontend runs at `http://localhost:5173`.

## Available scripts

```bash
npm run dev
npm run build
npm run lint
npm run preview
```

## API proxy

The frontend uses Vite's dev server proxy to send `/api` requests to the backend:

```ts
server: {
  proxy: {
    '/api': 'http://localhost:5000',
  },
}
```

If the backend URL changes, update `vite.config.ts`.

## Notes

- API calls are centralized in `src/api/tasks.ts`.
- Shared task shape is defined in `src/types/todo.ts`.
- The backend supports updating task text, but the frontend does not currently expose an edit UI.
- Completed tasks are hidden by default unless the user enables the completed-task toggle.

## Troubleshooting

- If the app starts but cannot load tasks, confirm the backend is running.
- If the browser shows proxy or network errors, confirm the backend is available at `http://localhost:5000`.
- If dependencies are missing, run `npm install`.
