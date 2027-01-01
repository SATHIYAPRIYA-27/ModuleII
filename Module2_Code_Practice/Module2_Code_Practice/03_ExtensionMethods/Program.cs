using System;

static class StringExtensions
{
    public static string AddWelcome(this string name)
    {
        return "Welcome " + name;
    }

    public static string AddMessage(this string message)
    {
        return message + " to Module 2!";
    }
}

class Program
{
    static void Main()
    {
        string name = "Priya";

        // Extension methods can be called like instance methods.
        string result = name.AddWelcome().AddMessage();

        // Normal method chaining example.
        string cleaned = "  hello  ".Trim().ToUpper();

        Console.WriteLine(result);
        Console.WriteLine(cleaned);
    }
}
