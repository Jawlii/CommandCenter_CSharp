using System.Threading.Tasks;

public interface ICommand
{
    string Name { get; }
    Task ExecuteAsync(CommandCenter center);
}