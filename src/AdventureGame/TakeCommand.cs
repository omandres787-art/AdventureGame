namespace AdventureGame;

public class TakeCommand : ICommand
{
	public string Name => Program.TAKE;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by an item name.");
			return false;
		}

		string itemName = string.Join(" ", words, 1, words.Length - 1);
		bool took = player.TryTake(itemName, out string message);
		Console.WriteLine(message);
		return took;
	}
}
