using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class CommandCenter
{
    public string UserName { get; private set; }
    public bool IsOperational { get; private set; }
    public int CommandsProcessed { get; private set; }

    private readonly Dictionary<string, ICommand> _commands;
    private readonly List<string> _commandHistory;

    public CommandCenter()
    {
        UserName = "Guest";
        IsOperational = true;
        CommandsProcessed = 0;
        _commandHistory = new List<string>();

        _commands = new Dictionary<string, ICommand>
        {
            { "help", new HelpCommand() },
            { "set_name", new SetNameCommand() },
            { "status", new StatusCommand() },
            { "history", new HistoryCommand() },
            { "search", new SearchHistoryCommand() },
            { "run_diagnostics", new RunDiagnosticsCommand() }
        };
    }

    public async Task RunAsync()
    {
        Console.WriteLine("Welcome to the Command Center!");
        Console.WriteLine("Type 'help' to see available commands.");

        while (IsOperational)
        {
            Console.Write("\n> ");
            string input = Console.ReadLine()?.Trim().ToLower();
            CommandsProcessed++;
            _commandHistory.Add(input);

            if (input == "exit")
            {
                Console.WriteLine("Goodbye, Commander!");
                IsOperational = false;
                break;
            }

            if (_commands.ContainsKey(input))
            {
                await _commands[input].ExecuteAsync(this);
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

    public List<string> GetCommandHistory()
    {
        return _commandHistory;
    }
}