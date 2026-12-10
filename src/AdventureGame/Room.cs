namespace AdventureGame;

public class Room
{
	public const string NORTH = "NORTH";
	public const string SOUTH = "SOUTH";
	public const string EAST = "EAST";
	public const string WEST = "WEST";

	public string Name { get; }
	public string Description { get; set; }
	public bool IsDark { get; set; }
	public bool HasGrue { get; set; }

	private readonly List<Item> _items = new List<Item>();
	private readonly Dictionary<string, Door> _doors = new Dictionary<string, Door>(StringComparer.Ordinal);
	private readonly List<Lever> _levers = new List<Lever>();
	private readonly List<Enemy> _enemies = new List<Enemy>();

	public IReadOnlyList<Item> Items => _items.AsReadOnly();
	public IReadOnlyList<Lever> Levers => _levers.AsReadOnly();
	public IReadOnlyList<Enemy> Enemies => _enemies.AsReadOnly();

	public Room? North { get; private set; }
	public Room? South { get; private set; }
	public Room? East { get; private set; }
	public Room? West { get; private set; }

	public Room(string name, string description, bool isDark = false, bool hasGrue = false)
	{
		Name = name;
		Description = description;
		IsDark = isDark;
		HasGrue = hasGrue;
	}

	public bool IsLitFor(Player player)
	{
		ArgumentNullException.ThrowIfNull(player);

		if (!IsDark)
		{
			return true;
		}

		return HasLitLamp() || (ReferenceEquals(player.CurrentRoom, this) && player.HasLitLamp());
	}

	private bool HasLitLamp()
	{
		return _items.Exists(item => item is Lamp lamp && lamp.IsLit);
	}

	public Room? GetNeighbor(string direction)
	{
		return direction switch
		{
			NORTH => North,
			SOUTH => South,
			EAST => East,
			WEST => West,
			_ => null
		};
	}

	public Door? GetDoor(string direction)
	{
		return _doors.TryGetValue(direction, out Door? door) ? door : null;
	}

	public static string GetReciprocalDirection(string direction)
	{
		return direction switch
		{
			NORTH => SOUTH,
			SOUTH => NORTH,
			EAST => WEST,
			WEST => EAST,
			_ => throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction))
		};
	}

	public void Connect(string direction, Room room, Door? door = null)
	{
		ArgumentNullException.ThrowIfNull(room, nameof(room));

		if (ReferenceEquals(this, room))
		{
			throw new InvalidOperationException("A room cannot be its own neighbor.");
		}

		string reciprocalDirection = GetReciprocalDirection(direction);

		Room? thereFromHere = this.GetNeighbor(direction);
		Room? hereFromThere = room.GetNeighbor(reciprocalDirection);

		if (thereFromHere is not null || hereFromThere is not null)
		{
			throw new InvalidOperationException("One or both rooms have a preexisting connection.");
		}

		this.SetNeighbor(direction, room);
		room.SetNeighbor(reciprocalDirection, this);

		if (door is not null)
		{
			this.SetDoor(direction, door);
			room.SetDoor(reciprocalDirection, door);
		}
	}

	private void SetNeighbor(string direction, Room neighbor)
	{
		switch (direction)
		{
			case NORTH: North = neighbor; break;
			case SOUTH: South = neighbor; break;
			case EAST: East = neighbor; break;
			case WEST: West = neighbor; break;
			default: throw new ArgumentException($"Use {NORTH}, {SOUTH}, {EAST}, or {WEST}.", nameof(direction));
		}
	}

	private void SetDoor(string direction, Door door)
	{
		_doors[direction] = door;
	}

	public void PlaceItem(Item item)
	{
		ArgumentNullException.ThrowIfNull(item);

		if (_items.Exists(current => ReferenceEquals(current, item)))
		{
			throw new InvalidOperationException("This room already contains the item.");
		}

		_items.Add(item);
	}

	public void RemoveItem(Item item)
	{
		ArgumentNullException.ThrowIfNull(item);

		int itemIndex = _items.FindIndex(current => ReferenceEquals(current, item));

		if (itemIndex < 0)
		{
			throw new InvalidOperationException("This room does not contain the item.");
		}

		_items.RemoveAt(itemIndex);
	}

	public Item? FindItem(string itemName)
	{
		return _items.Find(item => string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));
	}

	public void AddLever(Lever lever)
	{
		ArgumentNullException.ThrowIfNull(lever);

		if (_levers.Exists(current => ReferenceEquals(current, lever)))
		{
			throw new InvalidOperationException("This room already contains the lever.");
		}

		_levers.Add(lever);
	}

	public Lever? FindLever(string leverName)
	{
		return _levers.Find(lever => string.Equals(lever.Name, leverName, StringComparison.OrdinalIgnoreCase));
	}

	public void AddEnemy(Enemy enemy)
	{
		ArgumentNullException.ThrowIfNull(enemy);

		if (_enemies.Exists(current => ReferenceEquals(current, enemy)))
		{
			throw new InvalidOperationException("This room already contains the enemy.");
		}

		_enemies.Add(enemy);
	}

	public Enemy? FindEnemy(string enemyName)
	{
		return _enemies.Find(enemy =>
			enemy.IsAlive && string.Equals(enemy.Name, enemyName, StringComparison.OrdinalIgnoreCase));
	}
}
