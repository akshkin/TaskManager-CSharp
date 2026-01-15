namespace TodoList.Helpers;

public static class Validators
{
    public static string ValidateResponse(string field)
    {
        string response = Console.ReadLine();

        while (string.IsNullOrEmpty(response))
        {
            ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, $"{field} cannot be empty. Please try again");
            Console.Write($"{field}: ");
            response = Console.ReadLine();
        }
        return response;
    }

    public static DateTime ValidateDate(string input)
    {
        while (!DateTime.TryParse(input, out DateTime date))
        {
            ConsoleHelpers.ChangeTextColor(ConsoleColor.Red, "Invalid date. Try again (YYYY-MM-DD): ");
            Console.Write("Date: ");
            input = Console.ReadLine();
        }
        return DateTime.Parse(input);
    }

    public static bool TryParseIndex(string input, int max, out int index)
    {
        if (int.TryParse(input, out index))
        {
            index--; // convert 1-based to 0-based
            return index >= 0 && index < max;
        }
        return false;
    }

}
