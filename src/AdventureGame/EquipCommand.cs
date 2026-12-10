namespace AdventureGame;

public class EquipCommand : ICommand
{
	public string Name => Program.EQUIP;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length < 2)
		{
			Console.WriteLine($"Use {Name} followed by a weapon name.");
			return false;
		}

		string weaponName = string.Join(" ", words, 1, words.Length - 1);
		bool equipped = player.TryEquip(weaponName, out string message);
		Console.WriteLine(message);
		return equipped;
	}
}
