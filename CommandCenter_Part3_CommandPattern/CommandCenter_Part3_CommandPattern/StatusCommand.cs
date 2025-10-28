using System;

public class StatusCommand : ICommand
{
    public string Name => "status";

    public void Execute(CommandCenter center)
    {
        Console.WriteLine("\n--- SYSTEM STATUS ---");
        Console.WriteLine($"User: {center.UserName}");
        Console.WriteLine($"Operational: {center.IsOperational}");
        Console.WriteLine($"Commands Processed: {center.CommandsProcessed}");
    }
}