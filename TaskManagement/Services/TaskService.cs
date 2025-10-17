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

    public async Task<Tasks> CreateTaskAsync(string title, string description)
    {
        var newTask = new Tasks
        {
            Title = title,
            Description = description,
            IsCompleted = false,
            CreatedAt = DateTime.Now
        };

        await _taskRepository.Create(newTask);
        return newTask;
    }

    public async Task<List<Tasks>> GetAllTasksAsync()
    {
        return await _taskRepository.GetAll();
    }

    public async Task<Tasks?> GetTaskByIdAsync(int id)
    {
        return await _taskRepository.GetById(id);
    }

    public async Task<bool> UpdateTaskAsync(int id, string title, string description, bool isCompleted)
    {
        var existing = await _taskRepository.GetById(id);
        if (existing == null)
            return false;

        existing.Title = title;
        existing.Description = description;
        existing.IsCompleted = isCompleted;

        return await _taskRepository.Update(existing);
    }

    public async Task<bool> DeleteTaskAsync(int id)
    {
        return await _taskRepository.Delete(id);
    }
}
