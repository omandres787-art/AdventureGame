using static AdventureGame.Room;

namespace AdventureGame;

public class Player
{
	public Room CurrentRoom { get; private set; }
	public bool IsAlive { get; private set; } = true;
	public Room? PreviousRoom { get; private set; }

	private readonly List<Item> _inventory = new List<Item>();

	public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();

	public Player(Room startingRoom)
	{
		CurrentRoom = startingRoom ?? throw new ArgumentNullException(nameof(startingRoom));
	}

	public bool CanRetreatInDarkness(Room destination)
	{
		return CurrentRoom.IsDark
			&& PreviousRoom is not null
			&& ReferenceEquals(destination, PreviousRoom)
			&& !destination.IsDark;
	}

	public bool CheckGrue(out string message)
	{
		if (CurrentRoom.IsDark && CurrentRoom.HasGrue)
		{
			IsAlive = false;
			message = "You have been eaten by a grue! Game over.";
			return true;
		}

		message = string.Empty;
		return false;
	}

	public bool TryMove(string direction, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot move because you have been eaten by a grue.";
			return false;
		}

		if (direction != NORTH && direction != SOUTH && direction != EAST && direction != WEST)
		{
			message = $"Unknown direction {direction}. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.";
			return false;
		}

		Room? destination = CurrentRoom.GetNeighbor(direction);

		if (destination is null)
		{
			message = $"There is no exit {direction} from {CurrentRoom.Name}.";
			return false;
		}

		if (CurrentRoom.IsDark && !CanRetreatInDarkness(destination))
		{
			message = "It is pitch dark. You cannot find an exit in that direction.";
			return false;
		}

		PreviousRoom = CurrentRoom;
		CurrentRoom = destination;
		message = $"You move {direction} to {CurrentRoom.Name}.";
		return true;
	}

	public bool TryTake(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot take items because you have been eaten by a grue.";
			return false;
		}

		if (CurrentRoom.IsDark)
		{
			message = "It is pitch dark. You cannot see anything to take.";
			return false;
		}

		Item? item = CurrentRoom.FindItem(itemName);

		if (item is null)
		{
			message = $"There is no {itemName} in {CurrentRoom.Name}.";
			return false;
		}

		CurrentRoom.RemoveItem(item);
		_inventory.Add(item);
		message = $"You take the {item.Name}.";
		return true;
	}

	public bool TryDrop(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot drop items because you have been eaten by a grue.";
			return false;
		}

		int matchIndex = _inventory.FindIndex(item =>
			string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));

		if (matchIndex < 0)
		{
			message = $"You are not carrying {itemName}.";
			return false;
		}

		Item item = _inventory[matchIndex];
		CurrentRoom.PlaceItem(item);
		_inventory.RemoveAt(matchIndex);
		message = $"You drop the {item.Name}.";
		return true;
	}
}
