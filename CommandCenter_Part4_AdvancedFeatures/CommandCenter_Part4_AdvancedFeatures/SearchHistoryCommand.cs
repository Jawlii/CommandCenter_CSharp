using System;
using System.Linq;
using System.Threading.Tasks;

public class SearchHistoryCommand : ICommand
{
    public string Name => "search";

    public Task ExecuteAsync(CommandCenter center)
    {
        Console.Write("Enter search term: ");
        string term = Console.ReadLine()?.ToLower();

        var results = center.GetCommandHistory()
                            .Where(c => c.Contains(term))
                            .ToList();

        Console.WriteLine($"\n--- SEARCH RESULTS for '{term}' ---");
        if (results.Count == 0)
            Console.WriteLine("No matches found.");
        else
            results.ForEach(r => Console.WriteLine(r));

        return Task.CompletedTask;
    }
}