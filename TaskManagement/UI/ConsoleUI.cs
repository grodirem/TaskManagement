using TaskManagement.Enums;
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
            Console.WriteLine($"{(int)MenuOption.CreateTask}. Create Task");
            Console.WriteLine($"{(int)MenuOption.ViewAllTasks}. View All Tasks");
            Console.WriteLine($"{(int)MenuOption.ViewTaskById}. View Task by ID");
            Console.WriteLine($"{(int)MenuOption.UpdateTask}. Update Task");
            Console.WriteLine($"{(int)MenuOption.DeleteTask}. Delete Task");
            Console.WriteLine($"{(int)MenuOption.Exit}. Exit\n");
            Console.Write("Select an option: ");

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int optionValue) &&
                Enum.IsDefined(typeof(MenuOption), optionValue))
            {
                var option = (MenuOption)optionValue;

                switch (option)
                {
                    case MenuOption.CreateTask:
                        await CreateTaskAsync();
                        break;
                    case MenuOption.ViewAllTasks:
                        await ViewAllTasksAsync();
                        break;
                    case MenuOption.ViewTaskById:
                        await ViewTaskByIdAsync();
                        break;
                    case MenuOption.UpdateTask:
                        await UpdateTaskAsync();
                        break;
                    case MenuOption.DeleteTask:
                        await DeleteTaskAsync();
                        break;
                    case MenuOption.Exit:
                        exit = true;
                        break;
                }
            }
            else
            {
                Console.WriteLine("Invalid option. Try again.");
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

                if (task == null)
                {
                    Console.WriteLine("Task not found.");
                    return;
                }

                Console.WriteLine($"\nID: {task.Id}");
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Description: {task.Description}");
                Console.WriteLine($"Completed: {task.IsCompleted}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error has appeared during task searching: {ex.Message}");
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
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid ID format.");
            return;
        }

        var existingTask = await _taskService.GetTaskByIdAsync(id);
        if (existingTask == null)
        {
            Console.WriteLine("Task not found.");
            return;
        }

        Console.Write("Enter new title: ");
        string title = Console.ReadLine() ?? "";
        Console.Write("Enter new description: ");
        string description = Console.ReadLine() ?? "";
        Console.Write("Is completed? (y/n): ");
        bool isCompleted = Console.ReadLine()?.Trim().ToLower() == "y";

        bool success = await _taskService.UpdateTaskAsync(id, title, description, isCompleted);

        if (success)
            Console.WriteLine("Task updated successfully.");
        else
            Console.WriteLine("Task update failed.");
    }

    private async Task DeleteTaskAsync()
    {
        Console.Write("Enter Task ID to delete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            bool success = await _taskService.DeleteTaskAsync(id);

            if (success)
                Console.WriteLine("Task deleted successfully.");
            else
                Console.WriteLine("Task not found.");
        }
        else
        {
            Console.WriteLine("Invalid ID format.");
        }
    }


}
