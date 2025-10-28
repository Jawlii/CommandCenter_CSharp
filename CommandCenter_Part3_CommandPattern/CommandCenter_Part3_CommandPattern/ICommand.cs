public interface ICommand
{
    string Name { get; }
    void Execute(CommandCenter center);
}