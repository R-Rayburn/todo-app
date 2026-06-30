using Microsoft.EntityFrameworkCore;
using TodoApp.Api.Data;
using TodoApp.Api.Dtos;
using TodoApp.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITodoService, TodoService>();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

app.UseCors();

var tasks = app.MapGroup("/api/tasks");

tasks.MapGet("/", async (ITodoService service, bool includeCompleted = false, CancellationToken ct = default) =>
{
    var items = await service.GetAllAsync(includeCompleted, ct);
    return Results.Ok(items);
});

tasks.MapDelete("/completed", async (ITodoService service, CancellationToken ct = default) =>
{
    var count = await service.DeleteCompletedAsync(ct);
    return Results.Ok(new { deletedCount = count });
});

tasks.MapGet("/{id:int}", async (int id, ITodoService service, CancellationToken ct = default) =>
{
    var item = await service.GetByIdAsync(id, ct);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

tasks.MapPost("/", async (CreateTodoRequest request, ITodoService service, CancellationToken ct = default) =>
{
    var item = await service.CreateAsync(request, ct);
    return item is null ? Results.BadRequest(new { error = "Task text is required." }) : Results.Created($"/api/tasks/{item.Id}", item);
});

tasks.MapPatch("/{id:int}", async (int id, PatchTodoRequest request, ITodoService service, CancellationToken ct = default) =>
{
    var item = await service.PatchAsync(id, request, ct);
    return item is null ? Results.NotFound() : Results.Ok(item);
});

tasks.MapPost("/{id:int}/complete", async (int id, ITodoService service, CancellationToken ct = default) =>
{
    try
    {
        var item = await service.CompleteAsync(id, ct);
        return item is null ? Results.NotFound() : Results.Ok(item);
    }
    catch (InvalidOperationException)
    {
        return Results.Conflict(new { error = "Task is already completed." });
    }
});

tasks.MapPost("/{id:int}/reopen", async (int id, ITodoService service, CancellationToken ct = default) =>
{
    try
    {
        var item = await service.ReopenAsync(id, ct);
        return item is null ? Results.NotFound() : Results.Ok(item);
    }
    catch (InvalidOperationException)
    {
        return Results.Conflict(new { error = "Task is not completed." });
    }
});

app.Run();
