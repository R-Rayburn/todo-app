import type { TodoItem } from '../types/todo'

async function handleResponse<T>(response: Response): Promise<T> {
  if (!response.ok) {
    const body = await response.text()
    throw new Error(body || response.statusText)
  }

  return response.json() as Promise<T>
}

export async function getTasks(includeCompleted = false): Promise<TodoItem[]> {
  const params = new URLSearchParams()
  if (includeCompleted) {
    params.set('includeCompleted', 'true')
  }

  const query = params.toString()
  const url = query ? `/api/tasks?${query}` : '/api/tasks'
  const response = await fetch(url)
  return handleResponse<TodoItem[]>(response)
}

export async function getTask(id: number): Promise<TodoItem> {
  const response = await fetch(`/api/tasks/${id}`)
  return handleResponse<TodoItem>(response)
}

export async function createTask(task: string): Promise<TodoItem> {
  const response = await fetch('/api/tasks', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ task }),
  })
  return handleResponse<TodoItem>(response)
}

export async function patchTask(id: number, task: string): Promise<TodoItem> {
  const response = await fetch(`/api/tasks/${id}`, {
    method: 'PATCH',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({ task }),
  })
  return handleResponse<TodoItem>(response)
}

export async function completeTask(id: number): Promise<TodoItem> {
  const response = await fetch(`/api/tasks/${id}/complete`, {
    method: 'POST',
  })
  return handleResponse<TodoItem>(response)
}

export async function deleteCompletedTasks(): Promise<{ deletedCount: number }> {
  const response = await fetch('/api/tasks/completed', {
    method: 'DELETE',
  })
  return handleResponse<{ deletedCount: number }>(response)
}

export async function reopenTask(id: number): Promise<TodoItem> {
  const response = await fetch(`/api/tasks/${id}/reopen`, {
    method: 'POST',
  })
  return handleResponse<TodoItem>(response)
}
