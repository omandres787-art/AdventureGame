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
    public const string UNLOCK = "UNLOCK";
    public const string PULL = "PULL";
    public const string ATTACK = "ATTACK";
    public const string EQUIP = "EQUIP";
    public const string USE = "USE";
    public const string OPEN = "OPEN";
	public const string MAP = "MAP";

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
            new UnlockCommand(),
            new PullCommand(),
            new AttackCommand(),
            new EquipCommand(),
            new UseCommand(),
            new OpenCommand(),
			new MapCommand(),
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
        Room vault = new Room("Vault", "A stone vault housing an iron-bound reliquary.");
        Room armory = new Room("Armory", "A stone armory lined with weapon racks.");

        Door ironDoor = new Door("Iron Door", "VAULT-KEY");
        Door stoneGate = new Door("Stone Gate", "ARMORY-GATE");

        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        archive.Connect(EAST, vault, ironDoor);
        gallery.Connect(SOUTH, armory, stoneGate);

        Lever rustyLever = new Lever(
            "Rusty Lever",
            "An iron lever protruding from the gallery wall.",
            linkedDoor: stoneGate,
            unlocksKeyId: "ARMORY-GATE");
        gallery.AddLever(rustyLever);

        Enemy goblin = new Enemy("Goblin", "A snarling dungeon goblin gripping a jagged dagger.", maxHealth: 12, attackPower: 3);
        armory.AddEnemy(goblin);

        Lamp brassLamp = new Lamp("Brass Lamp", "A small brass oil lamp with a glass chimney.");
        Item oldCoin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
        Item copperRing = new Item("Copper Ring", "A small ring with a dull copper finish.");
        Key ironKey = new Key("Iron Key", "A heavy iron key stamped with a vault crest.", "VAULT-KEY");
        Key chestKey = new Key("Chest Key", "A slender golden key engraved with a sunburst.", "CHEST-KEY");
        Item crownOfDawn = new Item("Crown of Dawn", "An ancient golden crown set with a radiant sunstone.");
        TreasureChest reliquaryChest = new TreasureChest(
            "Reliquary Chest",
            "An iron-bound chest resting on a stone pedestal.",
            requiredKeyId: "CHEST-KEY",
            reward: crownOfDawn);
        Weapon steelSword = new Weapon("Steel Sword", "A balanced steel blade forged for close combat.", bonusDamage: 4);
        Potion healingPotion = new Potion("Healing Potion", "A glass vial filled with glowing crimson draught.", healAmount: 10);

        entrance.PlaceItem(brassLamp);
        gallery.PlaceItem(oldCoin);
        gallery.PlaceItem(copperRing);
        archive.PlaceItem(ironKey);
        vault.PlaceItem(reliquaryChest);
        armory.PlaceItem(steelSword);
        armory.PlaceItem(healingPotion);
        armory.PlaceItem(chestKey);

        Player player = new Player(entrance);
        IReadOnlyList<ICommand> commands = CreateCommands();

        Console.WriteLine("Adventure Game — Capstone Dungeon");
        Console.WriteLine($"Commands: {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, {UNLOCK} <direction>, {PULL} <lever name>, {ATTACK} <enemy name>, {EQUIP} <weapon name>, {USE} <item name>, {OPEN} <container name>, {MAP}, {QUIT}.");

        ShowRoom(player);

        while (true)
        {
            Console.Write("> ");

            string normalized = NormalizeInput(Console.ReadLine());

            if (normalized.Length == 0)
            {
                Console.WriteLine($"Enter {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, {UNLOCK} <direction>, {PULL} <lever name>, {ATTACK} <enemy name>, {EQUIP} <weapon name>, {USE} <item name>, {OPEN} <container name>, {MAP}, or {QUIT}.");
                continue;
            }

            string[] words = normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            ICommand? command = FindCommand(commands, words[0]);

            if (command is null)
            {
                Console.WriteLine($"Unknown command. Use {GO} <direction>, {LOOK}, {TAKE} <item name>, {DROP} <item name>, {INVENTORY}, {TURN_ON} <item name>, {TURN_OFF} <item name>, {UNLOCK} <direction>, {PULL} <lever name>, {ATTACK} <enemy name>, {EQUIP} <weapon name>, {USE} <item name>, {OPEN} <container name>, {MAP}, or {QUIT}.");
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
        Console.WriteLine($"  {NORTH}: {FormatExit(room, NORTH)}");
        Console.WriteLine($"  {SOUTH}: {FormatExit(room, SOUTH)}");
        Console.WriteLine($"   {EAST}: {FormatExit(room, EAST)}");
        Console.WriteLine($"   {WEST}: {FormatExit(room, WEST)}");

        List<Enemy> livingEnemies = room.Enemies.Where(enemy => enemy.IsAlive).ToList();
        if (livingEnemies.Count > 0)
        {
            string enemyList = string.Join(", ", livingEnemies.Select(enemy =>
                $"{enemy.Name} ({enemy.Health}/{enemy.MaxHealth} HP)"));
            Console.WriteLine($"  Enemies: {enemyList}");
        }

        if (room.Levers.Count > 0)
        {
            string leverList = string.Join(", ", room.Levers.Select(lever =>
                $"{lever.Name} ({(lever.IsPulled ? "pulled" : "unpulled")})"));
            Console.WriteLine($"  Levers: {leverList}");
        }

        if (room.Items.Count == 0)
        {
            Console.WriteLine("  Items: (none)");
            return;
        }

        string itemList = string.Join(", ", room.Items.Select(item => item.Name));
        Console.WriteLine($"  Items: {itemList}");
    }

    private static string FormatExit(Room room, string direction)
    {
        Room? neighbor = room.GetNeighbor(direction);

        if (neighbor is null)
        {
            return "(none)";
        }

        Door? door = room.GetDoor(direction);

        if (door is null)
        {
            return neighbor.Name;
        }

        string doorState = door.IsLocked ? "locked" : "unlocked";
        return $"{neighbor.Name} ({door.Name}, {doorState})";
    }

    public static void ShowInventory(Player player)
    {
        Console.WriteLine($"Status: {player.Health}/{player.MaxHealth} HP | Attack: {player.TotalAttackPower}");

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

            if (ReferenceEquals(player.EquippedWeapon, item))
            {
                Console.WriteLine($"  - {item.Name} (equipped): {item.Description}");
                continue;
            }

            Console.WriteLine($"  - {item.Name}: {item.Description}");
        }
    }

    public static void ShowMap(Player player)
    {
        string Label(Room? room)
        {
            if (room is null) return "????????";
            if (!player.VisitedRooms.Contains(room)) return "????????";
            return ReferenceEquals(player.CurrentRoom, room) ? $"[{room.Name}]" : room.Name;
        }

        Room? entrance = player.VisitedRooms.FirstOrDefault(r => r.Name == "Entrance");
        Room? gallery = entrance?.East ?? player.VisitedRooms.FirstOrDefault(r => r.Name == "Gallery");
        Room? archive = gallery?.North ?? player.VisitedRooms.FirstOrDefault(r => r.Name == "Archive");
        Room? vault = archive?.East ?? player.VisitedRooms.FirstOrDefault(r => r.Name == "Vault");
        Room? armory = gallery?.South ?? player.VisitedRooms.FirstOrDefault(r => r.Name == "Armory");

        Console.WriteLine("=== Dungeon Map ([Room] = Current Location) ===");
        Console.WriteLine($"                {Label(archive),-14} --- {Label(vault)}");
        Console.WriteLine("                      |");
        Console.WriteLine($"  {Label(entrance),-12} --- {Label(gallery)}");
        Console.WriteLine("                      |");
        Console.WriteLine($"                {Label(armory)}");
    }
}
