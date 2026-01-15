using System.Data.SqlTypes;
using TodoList.Models;
using TodoList.Services;

namespace TodoList.Helpers;

public static class ConsoleHelpers
{
    public static bool HasNoTodosMessage(List<TodoItem> todos)
    {
        if (todos.Count == 0)
        {
            ChangeTextColor(ConsoleColor.Yellow, "You have no tasks yet! Create a new task to add to the list");
            return true;
        }
        return false;
    }

    public static void ChangeTextColor(ConsoleColor color, string message)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void ShowTodoTable(List<TodoItem> todos, int selectedIndex = -1)
    {
        Console.WriteLine();
        Console.WriteLine(
            $"{"No.", -4}{"Title", -25}{"Due Date", -15}{"Project",-15}{"Status",-10}"
        );

        Console.WriteLine(new string('-', 80));

        for (int i = 0; i < todos.Count; i++)
        {
            var todo = todos[i];
            if (i == selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.DarkCyan;
                Console.ForegroundColor = ConsoleColor.Black;
            }
            Console.Write($"{(i + 1).ToString(),-4}");
            todo.PrintTodoItem();
            Console.ResetColor();
        }

        Console.WriteLine();
    }

    public static int SelectFromTable(List<TodoItem> todos, string action)
    {
        int index = 0;

        while (true)
        {
            Console.Clear();
            MenuManager.ShowHeader($"{action} a task");
            Console.WriteLine("Use arrow keys to navigate up and down, 'Enter' to select, 'Esc' to cancel or 'Spacebar' to toggle status\n");

            ShowTodoTable(todos, index);

            var key = Console.ReadKey(true).Key;

            switch (key)
            {
                case ConsoleKey.UpArrow:
                    if (index > 0) index--;
                    break;

                case ConsoleKey.DownArrow:
                    if (index < todos.Count - 1) index++;
                    break;

                case ConsoleKey.Enter:
                    return index;

                case ConsoleKey.Escape:
                    return -1;

                case ConsoleKey.Spacebar:
                    todos[index].Status = !todos[index].Status;
                    Console.Beep(800, 50);
                    ShowTodoTable(todos, index);
                    break;
            }
        }
    }
}
