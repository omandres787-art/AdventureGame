namespace AdventureGame;

public class QuitCommand : ICommand
{
	public string Name => Program.QUIT;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		if (words.Length != 1)
		{
			Console.WriteLine($"{Name} takes no arguments.");
			shouldQuit = false;
			return false;
		}

		Console.WriteLine("You leave the dungeon.");
		shouldQuit = true;
		return true;
	}
}
