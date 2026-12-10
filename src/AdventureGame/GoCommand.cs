using static AdventureGame.Room;

namespace AdventureGame;

public class GoCommand : ICommand
{
	public string Name => Program.GO;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length != 2)
		{
			Console.WriteLine($"Use {Name} followed by one direction: {NORTH}, {SOUTH}, {EAST}, or {WEST}.");
			return false;
		}

		string direction = words[1];
		bool moved = player.TryMove(direction, out string message);
		Console.WriteLine(message);

		if (moved)
		{
			Program.ShowRoom(player.CurrentRoom);

			if (player.CheckGrue(out string grueMessage))
			{
				Console.WriteLine(grueMessage);
				shouldQuit = true;
			}
		}
		else
		{
			Console.WriteLine($"You remain in {player.CurrentRoom.Name}.");
		}

		return moved;
	}
}
