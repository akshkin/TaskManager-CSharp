using TodoList.Services;

var todoStorage = new TodoStorage();
var todoManager = new TodoManager(todoStorage);
bool HasQuit = false;

while (HasQuit == false)
{
        Console.Clear();
        Console.WriteLine("Welcome to ToDoLy");
        MenuManager.ShowTodosCountDoneAndUndone(todoManager.GetTodos());
        MenuManager.ShowMenu();

        string choice = Console.ReadLine();
        Console.Clear();

        HasQuit = MenuManager.HandleChoice(choice, todoManager, todoStorage);
}




