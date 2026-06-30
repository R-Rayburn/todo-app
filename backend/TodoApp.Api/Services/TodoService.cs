using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Dtos;
using TodoApp.Api.Models;

namespace TodoApp.Api.Services;

public class TodoService(AppDbContext db) : ITodoService
{
    public async Task<IReadOnlyList<TodoItemDto>> GetAllAsync(
        bool includeCompleted,
        CancellationToken cancellationToken = default)
    {
        var query = db.TodoItems.AsNoTracking();

        if (!includeCompleted)
        {
            query = query.Where(t => t.CompletedAt == null);
        }

        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);

        return items.Select(MapToDto).ToList();
    }

    public async Task<TodoItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await db.TodoItems
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        return item is null ? null : MapToDto(item);
    }

    public async Task<TodoItemDto?> CreateAsync(
        CreateTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(request.Task))
        {
            return null;
        }

        var now = DateTime.UtcNow;
        var item = new TodoItem
        {
            Task = request.Task.Trim(),
            CreatedAt = now,
            UpdatedAt = now,
            CompletedAt = null
        };

        db.TodoItems.Add(item);
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(item);
    }

    public async Task<TodoItemDto?> PatchAsync(
        int id,
        PatchTodoRequest request,
        CancellationToken cancellationToken = default)
    {
        var item = await db.TodoItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (item is null)
        {
            return null;
        }

        if (request.Task is not null)
        {
            if (string.IsNullOrWhiteSpace(request.Task))
            {
                return null;
            }

            item.Task = request.Task.Trim();
            item.UpdatedAt = DateTime.UtcNow;
        }
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(item);
    }

    public async Task<TodoItemDto?> CompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await db.TodoItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (item is null)
        {
            return null;
        }

        if (item.CompletedAt is not null)
        {
            throw new InvalidOperationException("Task is already completed.");
        }

        var now = DateTime.UtcNow;
        item.CompletedAt = now;
        item.UpdatedAt = now;
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(item);
    }

    public async Task<int> DeleteCompletedAsync(CancellationToken cancellationToken = default)
    {
        return await db.TodoItems
            .Where(t => t.CompletedAt != null)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<TodoItemDto?> ReopenAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await db.TodoItems.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (item is null)
        {
            return null;
        }

        if (item.CompletedAt is null)
        {
            throw new InvalidOperationException("Task is not completed.");
        }

        item.CompletedAt = null;
        item.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync(cancellationToken);

        return MapToDto(item);
    }

    private static TodoItemDto MapToDto(TodoItem item) =>
        new(item.Id, item.Task, item.CreatedAt, item.UpdatedAt, item.CompletedAt);
}
