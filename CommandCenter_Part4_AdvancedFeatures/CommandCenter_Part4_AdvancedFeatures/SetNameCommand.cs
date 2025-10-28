using System;
using System.Threading.Tasks;

public class SetNameCommand : ICommand
{
    public string Name => "set_name";

    public Task ExecuteAsync(CommandCenter center)
    {
        Console.Write("Enter new username: ");
        string newName = Console.ReadLine();
        center.UpdateUserName(newName);
        Console.WriteLine($"Username updated to: {newName}");
        return Task.CompletedTask;
    }
}