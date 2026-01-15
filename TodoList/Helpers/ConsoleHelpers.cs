using TodoList.Models;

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

    public static void ShowTodoList(List<TodoItem> list)
    {
        int i = 1;

        Console.WriteLine("No.| Title  |  Project  |  Due Date   |  Status");
        Console.WriteLine("-----------------------------------------------");
        foreach (TodoItem Todo in list)
        {
            Console.Write($"{i++}) ");
            Todo.PrintTodoItem();
        }
    }

    public static void ChangeTextColor(ConsoleColor color, string message)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(message);
        Console.ResetColor();
    }

}
