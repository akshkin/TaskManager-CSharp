using System;
using System.Collections.Generic;
using System.Text;
using TodoList.Helpers;
using TodoList.Models;

namespace TodoList.Services;

public static class MenuManager
{
    public static void ShowHeader(string headerString)
    {
        ConsoleHelpers.ChangeTextColor(ConsoleColor.Blue, headerString.ToUpper());
        Console.WriteLine();
    }

    public static void ShowTodosCountDoneAndUndone(List<TodoItem> todos)
    {
        int toDo = todos.Count(t => !t.Status);
        int done = todos.Count(t => t.Status);
        ConsoleHelpers.ChangeTextColor(ConsoleColor.Blue, $"\nYou have {toDo} task(s) to do and {done} task(s) are done\n");
    }

    public static void ShowMenu()
    {
        Console.WriteLine("Pick an option:");
        Console.WriteLine("(1) Show task list (by date or project)");
        Console.WriteLine("(2) Add new Task");
        Console.WriteLine("(3) Edit task");
        Console.WriteLine("(4) Remove a task");
        Console.WriteLine("(5) Save and Quit");
        Console.WriteLine("(6) Populate demo data");
    }

    public static bool HandleChoice(string choice, TodoManager manager, TodoStorage storage)
    {
        switch (choice)
        {
            case "1":
                MenuActions.ShowList(manager);
                return false;

            case "2":
                ShowHeader("Add a new task");
                MenuActions.AddTask(manager, storage);
                return false;

            case "3":
                ShowHeader("Edit a task");
                MenuActions.EditTask(manager, storage);
                return false;

            case "4":
                ShowHeader("Delete a task");
                MenuActions.RemoveTask(manager, storage);
                return false;

            case "5":
                storage.SaveTodos(manager.GetTodos());
                ConsoleHelpers.ChangeTextColor(ConsoleColor.Green, "All tasks saved!");
                Console.ReadKey();
                return true;

            case "6":
                MenuActions.AddDemoData(manager, storage);
                return false;

            default:
                ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, "Invalid option");
                Console.ReadKey();
                return false;
        }
    }    
}
