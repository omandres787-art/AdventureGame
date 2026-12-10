namespace AdventureGame;

public interface ICommand
{
	string Name { get; }
	bool Execute(string[] words, Player player, out bool shouldQuit);
}
