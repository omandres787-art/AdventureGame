using static AdventureGame.Room;

namespace AdventureGame;

public class Program
{
	public const string QUIT = "QUIT";
	public const string LOOK = "LOOK";
	public const string GO = "GO";
	public const string TAKE = "TAKE";
	public const string DROP = "DROP";
	public const string INVENTORY = "INVENTORY";
	public const string TURN_ON = "TURN_ON";
	public const string TURN_OFF = "TURN_OFF";

	public static IReadOnlyList<ICommand> CreateCommands()
	{
		return new ICommand[]
		{
			new GoCommand(),
			new LookCommand(),
			new TakeCommand(),
			new DropCommand(),
			new InventoryCommand(),
			new TurnOnCommand(),
			new TurnOffCommand(),
			new QuitCommand()
		};
	}

	public static ICommand? FindCommand(IReadOnlyList<ICommand> commands, string commandName)
	{
		foreach (ICommand command in commands)
		{
			if (command.Name == commandName)
			{
				return command;
			}
		}

		return null;
	}

	public static void Main()
	{
		Room entrance = new Room("Entrance", "A dry stone chamber with daylight spilling through the doorway.");
		Room gallery = new Room("Gallery", "A long gallery lined with faded banners.");
		Room archive = new Room(
			"Archive",
			"An archive whose shelves hold dust-covered chronicles.",
			isDark: true,
			hasGrue: true);

		entrance.Connect(EAST, gallery);
		gallery.Connect(NORTH, archive);

		Lamp brassLamp = new Lamp("Brass Lamp", "A small brass oil lamp with a glass chimney.");
		Item oldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
		Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
		Item brassToken = new Item("Brass Token", "A square brass token etched with a small tower.");

		entrance.PlaceItem(brassLamp);
		gallery.PlaceItem(oldCoin);
		gallery.PlaceItem(copperRing);
		archive.PlaceItem(brassToken);

		Player player = new Player(entrance);
		IReadOnlyList<ICommand> commands = CreateCommands();

		Console.WriteLine("Adventure Game — Lamp Lab");
		Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, {QUIT}.");

		ShowRoom(player);

		while (true)
		{
			Console.Write("> ");

			string normalized = NormalizeInput(Console.ReadLine());

			if (normalized.Length == 0)
			{
				Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, or {QUIT}.");
				continue;
			}

			string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
			ICommand? command = FindCommand(commands, words[0]);

			if (command is null)
			{
				Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, or {QUIT}.");
				continue;
			}

			command.Execute(words, player, out bool shouldQuit);

			if (shouldQuit)
			{
				break;
			}
		}
	}

	public static string NormalizeInput(string? input)
	{
		return input?.Trim().ToUpperInvariant() ?? QUIT;
	}

	public static void ShowRoom(Player player)
	{
		ShowRoom(player.CurrentRoom, player);
	}

	public static void ShowRoom(Room room, Player? player = null)
	{
		bool isLit = player is null ? !room.IsDark : room.IsLitFor(player);

		if (!isLit)
		{
			Console.WriteLine($"{room.Name}: It is pitch dark. You are likely to be eaten by a grue.");
			return;
		}

		Console.WriteLine($"{room.Name}: {room.Description}");
		Console.WriteLine($"  {NORTH}: {room.North?.Name ?? "(none)"}");
		Console.WriteLine($"  {SOUTH}: {room.South?.Name ?? "(none)"}");
		Console.WriteLine($"   {EAST}: {room.East?.Name ?? "(none)"}");
		Console.WriteLine($"   {WEST}: {room.West?.Name ?? "(none)"}");

		if (room.Items.Count == 0)
		{
			Console.WriteLine("  Items: (none)");
			return;
		}

		string itemList = string.Join(", ", room.Items.Select(item => item.Name));
		Console.WriteLine($"  Items: {itemList}");
	}

	public static void ShowInventory(Player player)
	{
		if (player.Inventory.Count == 0)
		{
			Console.WriteLine("Inventory: (empty)");
			return;
		}

		Console.WriteLine("Inventory:");

		foreach (Item item in player.Inventory)
		{
			if (item is Lamp lamp)
			{
				string lampState = lamp.IsLit ? "lit" : "unlit";
				Console.WriteLine($"  - {item.Name} ({lampState}): {item.Description}");
				continue;
			}

			Console.WriteLine($"  - {item.Name}: {item.Description}");
		}
	}
}
