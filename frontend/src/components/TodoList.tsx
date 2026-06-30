import { useCallback, useEffect, useState, type SubmitEvent } from 'react'
import {
  completeTask,
  createTask,
  deleteCompletedTasks,
  getTasks,
  reopenTask,
} from '../api/tasks'
import type { TodoItem } from '../types/todo'

export function TodoList() {
  const [tasks, setTasks] = useState<TodoItem[]>([])
  const [newTask, setNewTask] = useState('')
  const [showCompleted, setShowCompleted] = useState(false)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [submitting, setSubmitting] = useState(false)
  const [clearing, setClearing] = useState(false)

  const loadTasks = useCallback(async () => {
    setLoading(true)
    setError(null)

    try {
      const data = await getTasks(showCompleted)
      setTasks(data)
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to load tasks')
    } finally {
      setLoading(false)
    }
  }, [showCompleted])

  useEffect(() => {
    void loadTasks()
  }, [loadTasks])

  const completedTasks = tasks.filter((task) => task.completedAt)

  function handleCreate(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault()
    void createTodo()
  }

  async function createTodo() {
    const trimmed = newTask.trim()
    if (!trimmed) {
      return
    }

    setSubmitting(true)
    setError(null)

    try {
      await createTask(trimmed)
      setNewTask('')
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to create task')
    } finally {
      setSubmitting(false)
    }
  }

  async function handleComplete(id: number) {
    setError(null)

    try {
      await completeTask(id)
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to complete task')
    }
  }

  async function handleReopen(id: number) {
    setError(null)

    try {
      await reopenTask(id)
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to reopen task')
    }
  }

  async function handleClearCompleted() {
    if (
      !window.confirm(
        'Permanently delete all completed tasks? This cannot be undone.',
      )
    ) {
      return
    }

    setClearing(true)
    setError(null)

    try {
      await deleteCompletedTasks()
      await loadTasks()
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Failed to clear completed tasks')
    } finally {
      setClearing(false)
    }
  }

  return (
    <div className="todo-app">
      <header className="todo-header">
        <h1>// TODO:</h1>
        <label className="todo-toggle">
          <input
            type="checkbox"
            checked={showCompleted}
            onChange={(event) => setShowCompleted(event.target.checked)}
          />
          Show completed
        </label>
      </header>

      <form className="todo-form" onSubmit={handleCreate}>
        <input
          type="text"
          value={newTask}
          onChange={(event) => setNewTask(event.target.value)}
          placeholder="What needs to be done?"
          disabled={submitting}
        />
        <button type="submit" disabled={submitting || !newTask.trim()}>
          Add
        </button>
      </form>

      {error && <p className="todo-error">{error}</p>}
      {loading && <p className="todo-status">Loading tasks...</p>}

      {!loading && tasks.length === 0 && (
        <p className="todo-status">No tasks yet. Add one above.</p>
      )}

      <ul className="todo-list">
        {tasks.map((task) => (
          <li key={task.id} className={task.completedAt ? 'completed' : undefined}>
            <span>{task.task}</span>
            {!task.completedAt && (
              <button type="button" onClick={() => void handleComplete(task.id)}>
                Complete
              </button>
            )}
            {task.completedAt && showCompleted && (
              <button
                type="button"
                className="undo-button"
                onClick={() => void handleReopen(task.id)}
              >
                Undo
              </button>
            )}
          </li>
        ))}
      </ul>

      {showCompleted && completedTasks.length > 0 && (
        <footer className="todo-footer">
          <button
            type="button"
            className="clear-completed-button"
            onClick={() => void handleClearCompleted()}
            disabled={clearing}
          >
            {clearing ? 'Clearing...' : 'Clear completed tasks'}
          </button>
        </footer>
      )}
    </div>
  )
}
