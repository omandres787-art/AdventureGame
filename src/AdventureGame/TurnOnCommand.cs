namespace AdventureGame;

public class TurnOnCommand : ICommand
{
	public string Name => Program.TURN_ON;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by an item name.");
			return false;
		}

		bool wasLit = player.CurrentRoom.IsLitFor(player);
		string itemName = string.Join(" ", words, 1, words.Length - 1);
		bool turnedOn = player.TryTurnOnLamp(itemName, out string message);
		Console.WriteLine(message);

		if (turnedOn && !wasLit && player.CurrentRoom.IsLitFor(player))
		{
			Program.ShowRoom(player);
		}

		return turnedOn;
	}
}
