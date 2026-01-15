using TodoList.Helpers;
using TodoList.Models;

namespace TodoList.Services;

public static class MenuActions
{
    public static void ShowList(TodoManager manager)
    {
        var todos = manager.GetTodos();

        if (ConsoleHelpers.HasNoTodosMessage(todos))
        {
            Console.ReadKey();
            return;
        }

        Console.Write("Sort by 'd' (date) or 'p' (project): ");
        string input = Validators.ValidateResponse("Sorting parameter");

        List<TodoItem> list = input.Trim().ToLower() switch
        {
            "d" => manager.SortByDate(),
            "p" => manager.SortByProject(),
            _ => todos
        };

        ConsoleHelpers.ShowTodoList(list);
        Console.WriteLine("\nPress any key to go back to main menu");
        Console.ReadKey();
    }

    public static void AddTask(TodoManager manager, TodoStorage storage)
    {
        Console.Write("Enter Title: ");
        string title = Validators.ValidateResponse("Title");

        Console.Write("Enter due date (YYYY-MM-DD): ");
        string dateInput = Console.ReadLine();
        DateTime dueDate = Validators.ValidateDate(dateInput);

        Console.Write("Enter project name: ");
        string project = Validators.ValidateResponse("Project");

        manager.AddTodo(title, dueDate, project);
        storage.SaveTodos(manager.GetTodos());

        ConsoleHelpers.ChangeTextColor(ConsoleColor.Green, "Task added successfully!");
        Console.WriteLine("\nPress any key to go back to main menu");
        Console.ReadKey();
    }

    public static void EditTask(TodoManager manager, TodoStorage storage)
    {
        var todos = manager.GetTodos();

        if (ConsoleHelpers.HasNoTodosMessage(todos))
        {
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Select a task to edit:");
        ConsoleHelpers.ShowTodoList(todos);

        Console.Write("Enter number: ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int index) || index < 1 || index > todos.Count)
        {
            ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, "Invalid selection");
            Console.ReadKey();
            return;
        }

        TodoItem item = todos[index - 1];

        Console.WriteLine("Press Enter to keep current value.");

        Console.Write($"Title ({item.Title}): ");
        string newTitle = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newTitle))
            item.Title = newTitle;

        Console.Write($"Due date ({item.DueDate:yyyy-MM-dd}): ");
        string newDate = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newDate))
            item.DueDate = Validators.ValidateDate(newDate);

        Console.Write($"Project ({item.Project}): ");
        string newProject = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(newProject))
            item.Project = newProject;

        Console.Write("Mark as done? (y/n): ");
        if (Console.ReadLine().Trim().ToLower() == "y")
            item.Status = true;

        storage.SaveTodos(todos);

        ConsoleHelpers.ChangeTextColor(ConsoleColor.Green, "Task updated!");
        Console.WriteLine("\nPress any key to go back to main menu");
        Console.ReadKey();
    }

    public static void RemoveTask(TodoManager manager, TodoStorage storage)
    {
        var todos = manager.GetTodos();

        if (ConsoleHelpers.HasNoTodosMessage(todos))
        {
            Console.ReadKey();
            return;
        }

        Console.WriteLine("Select a task to delete:");
        ConsoleHelpers.ShowTodoList(todos);

        Console.Write("Enter number: ");
        string input = Console.ReadLine();

        if (!int.TryParse(input, out int index) || index < 1 || index > todos.Count)
        {
            ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, "Invalid selection");
            Console.ReadKey();
            return;
        }

        manager.RemoveTodo(index - 1);
        storage.SaveTodos(todos);

        ConsoleHelpers.ChangeTextColor(ConsoleColor.Green, "Task deleted!");
        Console.WriteLine("\nPress any key to go back to main menu");
        Console.ReadKey();
    }

    public static void AddDemoData(TodoManager manager, TodoStorage storage)
    {
        manager.AddTodo("Clean the house", new DateTime(2025, 12, 20), "Cleaning");
        manager.AddTodo("Do laundry", new DateTime(2025, 12, 20), "Cleaning");
        manager.AddTodo("Grocery shopping", new DateTime(2025, 12, 20), "Grocery");

        storage.SaveTodos(manager.GetTodos());

        ConsoleHelpers.ChangeTextColor(ConsoleColor.Green, "Demo data added!");
        Console.WriteLine("\nPress any key to go back to main menu");
        Console.ReadKey();
    }
}

