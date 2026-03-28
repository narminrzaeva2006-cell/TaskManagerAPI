using System.Text.Json;
using TaskManagerAPI.Models;

namespace TaskManagerAPI.Services;

public class TaskService
{
    private readonly string _filePath = "Data/tasks.json";
    private readonly JsonSerializerOptions _jsonOptions;

    public TaskService()
    {
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };
    }

    public async Task<List<TaskModel>> GetAllTasksAsync()
    {
        if (!File.Exists(_filePath))
            return new List<TaskModel>();

        var json = await File.ReadAllTextAsync(_filePath);
        return JsonSerializer.Deserialize<List<TaskModel>>(json, _jsonOptions) ?? new List<TaskModel>();
    }

    public async Task<TaskModel?> GetTaskByIdAsync(int id)
    {
        var tasks = await GetAllTasksAsync();
        return tasks.FirstOrDefault(t => t.Id == id);
    }

    public async Task<TaskModel> CreateTaskAsync(TaskModel newTask)
    {
        var tasks = await GetAllTasksAsync();
        
        var newId = tasks.Count > 0 ? tasks.Max(t => t.Id) + 1 : 1;
        newTask.Id = newId;
        newTask.IsCompleted = false;
        
        tasks.Add(newTask);
        await SaveTasksAsync(tasks);
        
        return newTask;
    }

    public async Task<bool> UpdateTaskAsync(int id, TaskModel updatedTask)
    {
        var tasks = await GetAllTasksAsync();
        var existingTask = tasks.FirstOrDefault(t => t.Id == id);
        
        if (existingTask == null)
            return false;
        
        existingTask.Title = updatedTask.Title;
        existingTask.Description = updatedTask.Description;
        existingTask.IsCompleted = updatedTask.IsCompleted;
        
        await SaveTasksAsync(tasks);
        return true;
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        var tasks = await GetAllTasksAsync();
        var task = tasks.FirstOrDefault(t => t.Id == id);
        
        if (task == null)
            return false;
        
        tasks.Remove(task);
        await SaveTasksAsync(tasks);
        return true;
    }

    public async Task<List<TaskModel>> GetCompletedTasksAsync()
    {
        var tasks = await GetAllTasksAsync();
        return tasks.Where(t => t.IsCompleted).ToList();
    }

    private async Task SaveTasksAsync(List<TaskModel> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, _jsonOptions);
        
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }
        
        await File.WriteAllTextAsync(_filePath, json);
    }
}