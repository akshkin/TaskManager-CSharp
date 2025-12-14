using TodoList;

string filePath = "C:\\Users\\aksh\\Todos.txt";
var TodoList = new List<TodoItem>();
LoadTodos();
bool HasQuit = false;

Console.WriteLine("Welcome to ToDoLy");

while (HasQuit == false)
{
    Console.Clear();
    int NumOfTasksToDo = TodoList.Count(item => !item.Status);
    int NumOfTasksDone = TodoList.Count(item => item.Status);

    Console.WriteLine($"\nYou have {NumOfTasksToDo} task(s) to do and {NumOfTasksDone} task(s) are done\n");
    Console.WriteLine("Pick an option:");
    Console.WriteLine("(1) Show task list (by date or project)");
    Console.WriteLine("(2) Add new Task");
    Console.WriteLine("(3) Edit task (edit, mark as done)");
    Console.WriteLine("(4) Remove a task");
    Console.WriteLine("(5) Save and Quit");
    Console.WriteLine("(6) Populate dummy data for demo purposes");

    string response = Console.ReadLine();
    switch(response)
    {
        case "1":
            if(HasNoTodosMessage()) break;
            Console.Write("How do you want to sort your list? Type 'd' for date or 'p' for project. ");
            string UserInput = ValidateResponse("Sorting parameter");
            switch(UserInput.Trim().ToLower())
            {
                    case "d":        
                    var list = TodoList.OrderBy(item => item.DueDate).ToList();
                    ShowTodoList(list);
                    break;
                case "p":
                    list = TodoList.OrderBy(item => item.Project).ToList();
                    ShowTodoList(list); 
                    break;
                default:
                    ShowTodoList(TodoList); //show in default order
                    break;
            }
            Console.WriteLine("Press any key to clear");
            Console.ReadLine();
            break;

        case "2":
            Console.Write("Enter Title: ");
            string Title = ValidateResponse("Title");

            Console.Write("Enter due date in format YYYY-MM-DD: ");
            string input = Console.ReadLine();
            DateTime date = ValidateDate(input);

            Console.Write("Enter project name: ");
            string Project = ValidateResponse("Project");

            TodoItem Todo = new TodoItem(Title, false, date, Project);
            TodoList.Add(Todo);
            SaveTodos();
            ChangeTextColor(ConsoleColor.Green, "Task added successfully!");
            Console.WriteLine("Press 'ENTER' to clear");
            Console.ReadLine();
            break;

        case "3":
            if (HasNoTodosMessage()) break;
            Console.WriteLine("Select a task to edit or mark as done by selecting the number: ");
            ShowTodoList(TodoList);
            string index = Console.ReadLine();
            if (int.TryParse(index, out int selectedIndex) && selectedIndex > 0 && selectedIndex <= TodoList.Count)         
            {
                TodoItem SelectedItem = TodoList[selectedIndex - 1];
                Console.WriteLine("If you do not want to change a field, just press 'Enter'.");
                Console.Write($"Current Title: {SelectedItem.Title}. New title:  ");
                string NewTitle = Console.ReadLine();
                if(!string.IsNullOrEmpty(NewTitle))
                {
                    SelectedItem.Title = NewTitle;
                }

                Console.Write($"Current Due date {SelectedItem.DueDate:yyyy-MM-dd}. New due date in format YYYY-MM-DD: ");
                string enteredDate = Console.ReadLine();
                DateTime dueDate = SelectedItem.DueDate;
                if(!string.IsNullOrEmpty(enteredDate))
                {
                    SelectedItem.DueDate = ValidateDate(enteredDate);
                }

                Console.Write($"Current project name: {SelectedItem.Project}. New Project name:  ");
                string NewProject = Console.ReadLine();
                if (!string.IsNullOrEmpty(NewProject))
                {
                    SelectedItem.Project = NewProject;
                }

                Console.Write("Mark as done? (y/n): ");
                if (Console.ReadLine().Trim().ToLower() == "y") 
                { 
                    SelectedItem.Status = true; 
                }
                SaveTodos();
                ChangeTextColor(ConsoleColor.Green, "Successfully made changes to the task!");
            }
            else
            {
                ChangeTextColor(ConsoleColor.Red, "Invalid item");
            }
            Console.WriteLine("Press 'ENTER' to clear");
            Console.ReadLine();
            break;

        case "4":
            if (HasNoTodosMessage()) break;
            Console.WriteLine("Select a task from the list below to delete by selecting the number");
            ShowTodoList(TodoList);
            index = Console.ReadLine();
            if (int.TryParse(index, out selectedIndex) && selectedIndex > 0 && selectedIndex <= TodoList.Count)
            {
                TodoItem SelectedItem = TodoList[selectedIndex - 1];
                TodoList.Remove(SelectedItem);
                SaveTodos();
                ChangeTextColor(ConsoleColor.Green, "Successfully deleted task!");
            }
            else
            {
                ChangeTextColor(ConsoleColor.Red, "Invalid input");
            }
            Console.WriteLine("Press 'ENTER' to clear");
            Console.ReadLine();
            break;

        case "5":
            HasQuit = true;
            SaveTodos();
            ChangeTextColor(ConsoleColor.Green , "All tasks saved!");
            Console.WriteLine("Press 'ENTER' to clear");
            Console.ReadLine();
            break;

        case "6":
            TodoList.Add(new TodoItem("clean the house", false, new DateTime(2025,12,20), "cleaning"));
            TodoList.Add(new TodoItem("do laundry", false, new DateTime(2025,12,20), "cleaning"));
            TodoList.Add(new TodoItem("do grocery shopping", false, new DateTime(2025,12,20), "grocery"));

            ChangeTextColor(ConsoleColor.Green, "Demo data populated");
            Console.WriteLine("Press 'ENTER' to clear");
            Console.ReadLine();
            break;

        default:
            ChangeTextColor(ConsoleColor.Red, "Invalid option");
            break;

    }
}

void LoadTodos()
{
    string line;
    if (!File.Exists(filePath)) return;
    StreamReader sr = new StreamReader(filePath);
   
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

            TodoList.Add(new TodoItem(title, status, dueDate, project));
        }
    }
    sr.Close();
}


void SaveTodos()
{
    try
    {
        //Pass the filepath and filename to the StreamWriter Constructor
        StreamWriter sw = new StreamWriter(filePath);
        //Write text
        foreach (var item in TodoList)
        {
            sw.WriteLine($"{item.Title}  {item.DueDate:yyyy-MM-dd}  {item.Status}  {item.Project}");
        }
        //Close the file
        sw.Close();
    }
    catch (Exception e)
    {
        ChangeTextColor(ConsoleColor.Red, $"Exception: {e.Message}");
    }
}

bool HasNoTodosMessage()
{
    if (TodoList.Count == 0)
    {
        ChangeTextColor(ConsoleColor.Yellow, "You have no tasks yet! Create a new task to add to the list");
        return true;
    }
    return false;
}

void ShowTodoList(List<TodoItem> list)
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

void ChangeTextColor(ConsoleColor color, string message)
{
    Console.ForegroundColor = color;
    Console.WriteLine(message);
    Console.ResetColor();
}


string ValidateResponse(string field)
{
    string response = Console.ReadLine();
    while (string.IsNullOrEmpty(response))
    {
        ChangeTextColor(ConsoleColor.Red, $"{field} cannot be empty. Please try again");
        response = Console.ReadLine();
    }
    return response;
}

DateTime ValidateDate(string input)
{
    while (!DateTime.TryParse(input, out DateTime date))
    {
        ChangeTextColor(ConsoleColor.Red, "Invalid date. Try again (YYYY-MM-DD): ");
        input = Console.ReadLine();
    }
    return DateTime.Parse(input);
}


