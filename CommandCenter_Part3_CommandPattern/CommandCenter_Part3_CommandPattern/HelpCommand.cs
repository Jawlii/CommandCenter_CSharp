using System;

public class HelpCommand : ICommand
{
    public string Name => "help";

    public void Execute(CommandCenter center)
    {
        Console.WriteLine("\nAvailable Commands:");
        Console.WriteLine(" help       - Show this help menu");
        Console.WriteLine(" set_name   - Change your username");
        Console.WriteLine(" status     - Show system status");
        Console.WriteLine(" exit       - Exit the program");
    }
}