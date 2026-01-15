using TodoList.Models;

namespace TodoList.Services;

public class TodoManager
{
    private readonly List<TodoItem> _todos;
    private readonly TodoStorage _storage;

    public TodoManager(TodoStorage storage)
    {
        _storage = storage;
        _todos = storage.LoadTodos();
    }

    public List<TodoItem> GetTodos() => _todos;

    public void AddTodo(string title, DateTime dueDate, string project)
    {
        _todos.Add(new TodoItem(title, false, dueDate, project));
        _storage.SaveTodos(_todos);
    }

    public void RemoveTodo(int index)
    {
        _todos.RemoveAt(index);
        _storage.SaveTodos(_todos);
    }

    public List<TodoItem> SortByDate() => _todos.OrderBy(t => t.DueDate).ToList();
    public List<TodoItem> SortByProject() => _todos.OrderBy(t => t.Project).ToList();

    public void Save() => _storage.SaveTodos(_todos);


}
