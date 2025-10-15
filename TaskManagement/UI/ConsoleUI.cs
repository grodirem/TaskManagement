using TaskManagement.Services;

namespace TaskManagement.UI;

public class ConsoleUI
{
    private readonly TaskService _taskService;

    public ConsoleUI(TaskService taskService)
    {
        _taskService = taskService;
    }

    public async Task RunMenuAsync()
    {
        bool exit = false;

        while (!exit)
        {
            Console.Clear();
            Console.WriteLine("1. Create Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. View Task by ID");
            Console.WriteLine("4. Update Task");
            Console.WriteLine("5. Delete Task");
            Console.WriteLine("0. Exit\n");
            Console.Write("Select an option: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await CreateTaskAsync();
                    break;
                case "2":
                    await ViewAllTasksAsync();
                    break;
                case "3":
                    await ViewTaskByIdAsync();
                    break;
                case "4":
                    await UpdateTaskAsync();
                    break;
                case "5":
                    await DeleteTaskAsync();
                    break;
                case "0":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Invalid option. Try again.");
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
        }
    }

    private async Task CreateTaskAsync()
    {
        Console.Write("Enter title: ");
        string title = Console.ReadLine() ?? "";
        Console.Write("Enter description: ");
        string description = Console.ReadLine() ?? "";

        var task = await _taskService.CreateTaskAsync(title, description);
        Console.WriteLine($"\nTask created with ID: {task.Id}");
    }

    private async Task ViewAllTasksAsync()
    {
        var tasks = await _taskService.GetAllTasksAsync();

        Console.WriteLine();
        if (tasks.Any())
        {
            foreach (var t in tasks)
            {
                Console.WriteLine($"ID: {t.Id}, Title: {t.Title}, Completed: {t.IsCompleted}");
            }
        }
        else
        {
            Console.WriteLine("No tasks found.");
        }
    }

    private async Task ViewTaskByIdAsync()
    {
        Console.Write("Enter Task ID: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            try
            {
                var task = await _taskService.GetTaskByIdAsync(id);
                Console.WriteLine($"\nID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Completed: {task.IsCompleted}");
            }
            catch
            {
                Console.WriteLine("Task not found.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID format.");
        }
    }

    private async Task UpdateTaskAsync()
    {
        Console.Write("Enter Task ID to update: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            Console.Write("Enter new title: ");
            string title = Console.ReadLine() ?? "";
            Console.Write("Enter new description: ");
            string description = Console.ReadLine() ?? "";
            Console.Write("Is completed? (y/n): ");
            bool isCompleted = Console.ReadLine()?.Trim().ToLower() == "y";

            try
            {
                await _taskService.UpdateTaskAsync(id, title, description, isCompleted);
                Console.WriteLine("Task updated successfully.");
            }
            catch
            {
                Console.WriteLine("Task not found or update failed.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID format.");
        }
    }

    private async Task DeleteTaskAsync()
    {
        Console.Write("Enter Task ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            try
            {
                await _taskService.DeleteTaskAsync(id);
                Console.WriteLine("Task deleted successfully.");
            }
            catch
            {
                Console.WriteLine("Task not found or delete failed.");
            }
        }
        else
        {
            Console.WriteLine("Invalid ID format.");
        }
    }
}
