using System;

public class SetNameCommand : ICommand
{
    public string Name => "set_name";

    public void Execute(CommandCenter center)
    {
        Console.Write("Enter new username: ");
        string newName = Console.ReadLine();
        center.UpdateUserName(newName);
        Console.WriteLine($"Username updated to: {newName}");
    }
}