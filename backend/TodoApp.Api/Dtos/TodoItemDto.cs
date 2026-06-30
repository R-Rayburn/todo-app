namespace TodoApp.Api.Dtos;

public record TodoItemDto(
    int Id,
    string Task,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    DateTime? CompletedAt);
