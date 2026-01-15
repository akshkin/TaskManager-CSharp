using System;
using System.Collections.Generic;
using System.Text;
using TodoList.Helpers;
using TodoList.Models;

namespace TodoList.Services;

public class TodoStorage
{
    private readonly string _filePath = "C:\\Users\\aksh\\Todos.txt";

    public List<TodoItem> LoadTodos()
    {
        var todos = new List<TodoItem>();
        string line;
        if (!File.Exists(_filePath)) return todos;
        StreamReader sr = new StreamReader(_filePath);

        while ((line = sr.ReadLine()) != null)
        {
            // split the string as each line looks like: Title  2025/12/10 False ProjectName
            string[] parts = line.Split("  ", StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length == 4)
            {
                string title = parts[0];
                DateTime dueDate = DateTime.Parse(parts[1]);
                bool status = bool.Parse(parts[2]);
                string project = parts[3];

                todos.Add(new TodoItem(title, status, dueDate, project));
            }
        }
        sr.Close();
        return todos;
    }

    public void SaveTodos(List<TodoItem> todos)
    {
        try
        {
            //Pass the filepath and filename to the StreamWriter Constructor
            StreamWriter sw = new StreamWriter(_filePath);
            //Write text
            foreach (var item in todos)
            {
                sw.WriteLine($"{item.Title}  {item.DueDate:yyyy-MM-dd}  {item.Status}  {item.Project}");
            }
            //Close the file
            sw.Close();
        }
        catch (Exception e)
        {
            ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, $"Exception: {e.Message}");
        }
    }
}
