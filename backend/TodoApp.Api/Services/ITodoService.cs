using TodoApp.Api.Dtos;

namespace TodoApp.Api.Services;

public interface ITodoService
{
    Task<IReadOnlyList<TodoItemDto>> GetAllAsync(bool includeCompleted, CancellationToken cancellationToken = default);
    Task<TodoItemDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TodoItemDto?> CreateAsync(CreateTodoRequest request, CancellationToken cancellationToken = default);
    Task<TodoItemDto?> PatchAsync(int id, PatchTodoRequest request, CancellationToken cancellationToken = default);
    Task<TodoItemDto?> CompleteAsync(int id, CancellationToken cancellationToken = default);
    Task<int> DeleteCompletedAsync(CancellationToken cancellationToken = default);
    Task<TodoItemDto?> ReopenAsync(int id, CancellationToken cancellationToken = default);
}
