namespace AdventureGame;

public class PullCommand : ICommand
{
	public string Name => Program.PULL;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by a lever name.");
			return false;
		}

		string leverName = string.Join(" ", words, 1, words.Length - 1);
		bool pulled = player.TryPullLever(leverName, out string message);
		Console.WriteLine(message);
		return pulled;
	}
}
