namespace TodoList.Models;

public class TodoItem
{
    public string Id;
    public string Title { get; set; }
    public bool Status { get; set; }
    public DateTime DueDate { get; set; }
    public string Project;

    public TodoItem(string title, bool status, DateTime dueDate, string project)
    {
        Id = DateTime.Now.ToString();
        Title = title;
        Status = status;
        DueDate = dueDate;
        Project = project;
    }

    public void PrintTodoItem()
    {
        string StatusText = "Pending";
        if (Status)
        {
            StatusText = "Completed";
        }
        Console.WriteLine($"{Title} | {Project} | {DueDate:yyyy-MM-dd} | {StatusText}");
    }
}
