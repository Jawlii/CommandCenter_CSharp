using System;
using System.Threading.Tasks;

public class HistoryCommand : ICommand
{
    public string Name => "history";

    public Task ExecuteAsync(CommandCenter center)
    {
        var history = center.GetCommandHistory();
        Console.WriteLine("\n--- COMMAND HISTORY ---");
        foreach (var cmd in history)
        {
            Console.WriteLine(cmd);
        }
        return Task.CompletedTask;
    }
}