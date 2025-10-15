using DAL.Interfaces;
using DAL.Models;

namespace TaskManagement.Services;

public class TaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Tasks> CreateTaskAsync(string title, string? description = null)
    {
        var task = new Tasks
        {
            Title = title,
            Description = description,
            IsCompleted = false,
            CreatedAt = DateTime.Now
        };

        await _taskRepository.Create(task);
        return task;
    }

    public async Task<List<Tasks>> GetAllTasksAsync()
    {
        return await _taskRepository.GetAll();
    }

    public async Task<Tasks> GetTaskByIdAsync(int id)
    {
        return await _taskRepository.GetById(id);
    }

    public async Task UpdateTaskAsync(int id, string title, string? description, bool isCompleted)
    {
        var task = await _taskRepository.GetById(id);
        task.Title = title;
        task.Description = description;
        task.IsCompleted = isCompleted;

        await _taskRepository.Update(task);
    }

    public async Task DeleteTaskAsync(int id)
    {
        await _taskRepository.Delete(id);
    }
}