using static AdventureGame.Room;

namespace AdventureGame;

public class UnlockCommand : ICommand
{
	public string Name => Program.UNLOCK;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length != 2)
		{
			Console.WriteLine($"Use {Name} followed by one direction: {NORTH}, {SOUTH}, {EAST}, or {WEST}.");
			return false;
		}

		string direction = words[1];
		bool unlocked = player.TryUnlockDoor(direction, out string message);
		Console.WriteLine(message);
		return unlocked;
	}
}
