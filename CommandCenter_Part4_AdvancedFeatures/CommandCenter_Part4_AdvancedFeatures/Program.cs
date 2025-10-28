using System;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        CommandCenter center = new CommandCenter();
        await center.RunAsync();
    }
}