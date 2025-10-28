using System;
using System.Threading.Tasks;

public class RunDiagnosticsCommand : ICommand
{
    public string Name => "run_diagnostics";

    public async Task ExecuteAsync(CommandCenter center)
    {
        Console.WriteLine("Running system diagnostics...");
        await Task.Delay(5000); // simulate long-running async operation
        Console.WriteLine("Diagnostics complete. All systems are nominal.");
    }
}