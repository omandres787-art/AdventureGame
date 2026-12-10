namespace AdventureGame;

public class InventoryCommand : ICommand
{
	public string Name => Program.INVENTORY;

	public bool Execute(string[] words, Player player, out bool shouldQuit)
	{
		shouldQuit = false;

		if (words.Length != 1)
		{
			Console.WriteLine($"{Name} takes no arguments.");
			return false;
		}

		Program.ShowInventory(player);
		return true;
	}
}
