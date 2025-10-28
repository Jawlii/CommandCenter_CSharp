using System;

public class CommandCenter
{
    public string UserName { get; private set; }
    public bool IsOperational { get; private set; }
    public int CommandsProcessed { get; private set; }

    public CommandCenter()
    {
        UserName = "Guest";
        IsOperational = true;
        CommandsProcessed = 0;
    }

    public void Run()
    {
        Console.WriteLine("Welcome to the Command Center!");
        Console.WriteLine("Type 'help' to see available commands.");

        while (IsOperational)
        {
            Console.Write("\n> ");
            string input = Console.ReadLine()?.Trim().ToLower();
            CommandsProcessed++;

            switch (input)
            {
                case "help":
                    ShowHelp();
                    break;
                case "set_name":
                    UserName = SetUserName();
                    break;
                case "status":
                    ShowStatus();
                    break;
                case "exit":
                    Console.WriteLine("Goodbye, Commander!");
                    IsOperational = false;
                    break;
                default:
                    Console.WriteLine("Invalid command. Type 'help' for a list of commands.");
                    break;
            }
        }
    }

    private void ShowHelp()
    {
        Console.WriteLine("\nAvailable Commands:");
        Console.WriteLine(" help       - Show this help menu");
        Console.WriteLine(" set_name   - Change your username");
        Console.WriteLine(" status     - Show system status");
        Console.WriteLine(" exit       - Exit the program");
    }

    private string SetUserName()
    {
        Console.Write("Enter new username: ");
        string newName = Console.ReadLine();
        Console.WriteLine($"Username updated to: {newName}");
        return newName;
    }

    private void ShowStatus()
    {
        Console.WriteLine("\n--- SYSTEM STATUS ---");
        Console.WriteLine($"User: {UserName}");
        Console.WriteLine($"Operational: {IsOperational}");
        Console.WriteLine($"Commands Processed: {CommandsProcessed}");
    }
}