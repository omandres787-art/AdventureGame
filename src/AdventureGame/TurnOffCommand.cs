namespace AdventureGame;

public class TurnOffCommand : ICommand
{
	public string Name => Program.TURN_OFF;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by an item name.");
			return false;
		}

		string itemName = string.Join(" ", words, 1, words.Length - 1);
		bool turnedOff = player.TryTurnOffLamp(itemName, out string message);
		Console.WriteLine(message);

		if (turnedOff && player.CheckGrue(out string grueMessage))
		{
			Console.WriteLine(grueMessage);
			shouldQuit = true;
		}

		return turnedOff;
	}
}
