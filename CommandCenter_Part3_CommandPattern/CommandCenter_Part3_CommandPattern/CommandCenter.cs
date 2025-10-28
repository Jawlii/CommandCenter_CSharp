using System;
using System.Collections.Generic;
using System.Windows.Input;

public class CommandCenter
{
    public string UserName { get; private set; }
    public bool IsOperational { get; private set; }
    public int CommandsProcessed { get; private set; }

    private readonly Dictionary<string, ICommand> _commands;

    public CommandCenter()
    {
        UserName = "Guest";
        IsOperational = true;
        CommandsProcessed = 0;

        _commands = new Dictionary<string, ICommand>
        {
            { "help", new HelpCommand() },
            { "set_name", new SetNameCommand() },
            { "status", new StatusCommand() }
        };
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

            if (input == "exit")
            {
                Console.WriteLine("Goodbye, Commander!");
                IsOperational = false;
                break;
            }

            if (_commands.ContainsKey(input))
            {
                _commands[input].Execute(this);
            }
            else
            {
                Console.WriteLine("Invalid command. Type 'help' for a list of commands.");
            }
        }
    }

    public void UpdateUserName(string newName)
    {
        UserName = newName;
    }
}