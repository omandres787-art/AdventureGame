namespace AdventureGame;

public class AttackCommand : ICommand
{
	public string Name => Program.ATTACK;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by an enemy name.");
			return false;
		}

		string enemyName = string.Join(" ", words, 1, words.Length - 1);
		bool attacked = player.TryAttack(enemyName, out string message);
		Console.WriteLine(message);

		if (!player.IsAlive)
		{
			shouldQuit = true;
		}

		return attacked;
	}
}
