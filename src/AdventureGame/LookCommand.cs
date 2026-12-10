namespace AdventureGame;

public class LookCommand : ICommand
{
	public string Name => Program.LOOK;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length != 1)
		{
			Console.WriteLine($"{Name} takes no arguments.");
			return false;
		}

		Program.ShowRoom(player.CurrentRoom);
		return true;
	}
}
