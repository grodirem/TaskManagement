using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.Extensions.Configuration;
using TaskManagement.Services;
using TaskManagement.UI;

namespace TaskManagement;

class Program
{
    static async Task Main(string[] args)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection");

        ITaskRepository taskRepository = new TaskRepository(connectionString);
        var taskService = new TaskService(taskRepository);
        var consoleUI = new ConsoleUI(taskService);

        await consoleUI.RunMenuAsync();
    }
}
