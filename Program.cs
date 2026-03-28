using TaskManagerAPI.Models;
using TaskManagerAPI.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<TaskService>();

var app = builder.Build();

app.MapGet("/api/tasks", async (TaskService taskService) =>
{
    var tasks = await taskService.GetAllTasksAsync();
    return Results.Ok(tasks);
});

app.MapGet("/api/tasks/{id:int}", async (int id, TaskService taskService) =>
{
    var task = await taskService.GetTaskByIdAsync(id);
    return task is not null ? Results.Ok(task) : Results.NotFound();
});

app.MapPost("/api/tasks", async (TaskModel newTask, TaskService taskService) =>
{
    var createdTask = await taskService.CreateTaskAsync(newTask);
    return Results.Created($"/api/tasks/{createdTask.Id}", createdTask);
});

app.MapPut("/api/tasks/{id:int}", async (int id, TaskModel updatedTask, TaskService taskService) =>
{
    var result = await taskService.UpdateTaskAsync(id, updatedTask);
    return result ? Results.Ok(updatedTask) : Results.NotFound();
});

app.MapDelete("/api/tasks/{id:int}", async (int id, TaskService taskService) =>
{
    var result = await taskService.DeleteTaskAsync(id);
    return result ? Results.NoContent() : Results.NotFound();
});

app.MapGet("/api/tasks/completed", async (TaskService taskService) =>
{
    var completedTasks = await taskService.GetCompletedTasksAsync();
    return Results.Ok(completedTasks);
});

app.Run();