using System;
using System.Threading.Tasks;

public class HelpCommand : ICommand
{
    public string Name => "help";

    public Task ExecuteAsync(CommandCenter center)
    {
        Console.WriteLine("\nAvailable Commands:");
        Console.WriteLine(" help              - Show this help menu");
        Console.WriteLine(" set_name          - Change your username");
        Console.WriteLine(" status            - Show system status");
        Console.WriteLine(" history           - Show all previous commands");
        Console.WriteLine(" search            - Search command history");
        Console.WriteLine(" run_diagnostics   - Run async system diagnostics");
        Console.WriteLine(" exit              - Exit the program");
        return Task.CompletedTask;
    }
}