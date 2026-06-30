namespace TodoApp.Api.Models;

public class TodoItem
{
    public int Id { get; set; }
    public string Task { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
