using static AdventureGame.Room;

namespace AdventureGame;

public class Player : Actor
{
	public Room CurrentRoom { get; private set; }
	public Room? PreviousRoom { get; private set; }
	public Weapon? EquippedWeapon { get; private set; }
	public bool HasWon { get; private set; }
	public int TotalAttackPower => AttackPower + (EquippedWeapon?.BonusDamage ?? 0);

	private readonly List<Item> _inventory = new List<Item>();
	private readonly HashSet<Room> _visitedRooms = new HashSet<Room>();

	public IReadOnlyList<Item> Inventory => _inventory.AsReadOnly();
	public IReadOnlyCollection<Room> VisitedRooms => _visitedRooms;

	public Player(Room startingRoom, int maxHealth = 20, int attackPower = 5)
		: base("Hero", maxHealth, attackPower)
	{
		CurrentRoom = startingRoom ?? throw new ArgumentNullException(nameof(startingRoom));
		_visitedRooms.Add(CurrentRoom);
	}

	public void Heal(int amount)
	{
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(amount), "Heal amount cannot be negative.");
		}

		Health = Math.Min(MaxHealth, Health + amount);
	}

	public bool HasLitLamp()
	{
		return _inventory.Exists(item => item is Lamp lamp && lamp.IsLit);
	}

	public bool CanRetreatInDarkness(Room destination)
	{
		return !CurrentRoom.IsLitFor(this)
			&& PreviousRoom is not null
			&& ReferenceEquals(destination, PreviousRoom)
			&& destination.IsLitFor(this);
	}

	public bool CheckGrue(out string message)
	{
		if (!CurrentRoom.IsLitFor(this) && CurrentRoom.HasGrue)
		{
			Health = 0;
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
			message = "You cannot move because you are dead.";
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

		if (!CurrentRoom.IsLitFor(this) && !CanRetreatInDarkness(destination))
		{
			message = "It is pitch dark. You cannot find an exit in that direction.";
			return false;
		}

		Door? door = CurrentRoom.GetDoor(direction);

		if (door is not null && door.IsLocked)
		{
			message = $"The {door.Name} to the {direction} is locked.";
			return false;
		}

		PreviousRoom = CurrentRoom;
		CurrentRoom = destination;
		_visitedRooms.Add(CurrentRoom);
		message = $"You move {direction} to {CurrentRoom.Name}.";
		return true;
	}

	public bool TryUnlockDoor(string direction, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot unlock doors because you are dead.";
			return false;
		}

		if (direction != NORTH && direction != SOUTH && direction != EAST && direction != WEST)
		{
			message = $"Unknown direction {direction}. Choose {NORTH}, {SOUTH}, {EAST}, or {WEST}.";
			return false;
		}

		if (!CurrentRoom.IsLitFor(this))
		{
			message = "It is pitch dark. You cannot see a lock to unlock.";
			return false;
		}

		Room? destination = CurrentRoom.GetNeighbor(direction);

		if (destination is null)
		{
			message = $"There is no exit {direction} from {CurrentRoom.Name}.";
			return false;
		}

		Door? door = CurrentRoom.GetDoor(direction);

		if (door is null)
		{
			message = $"There is no door to the {direction}.";
			return false;
		}

		if (!door.IsLocked)
		{
			message = $"The {door.Name} is already unlocked.";
			return false;
		}

		Key? matchingKey = null;

		foreach (Item item in _inventory)
		{
			if (item is Key key)
			{
				if (string.Equals(key.KeyId, door.RequiredKeyId, StringComparison.OrdinalIgnoreCase))
				{
					matchingKey = key;
					break;
				}
			}
		}

		if (matchingKey is null)
		{
			bool hasAnyKey = _inventory.Exists(item => item is Key);
			message = hasAnyKey
				? $"None of your keys fit the {door.Name}."
				: $"You do not have a key for the {door.Name}.";
			return false;
		}

		return door.TryUnlock(matchingKey, out message);
	}

	public bool TryPullLever(string leverName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot pull levers because you are dead.";
			return false;
		}

		if (!CurrentRoom.IsLitFor(this))
		{
			message = "It is pitch dark. You cannot see any lever to pull.";
			return false;
		}

		Lever? lever = CurrentRoom.FindLever(leverName);

		if (lever is null)
		{
			message = $"There is no {leverName} in {CurrentRoom.Name}.";
			return false;
		}

		return lever.Pull(out message);
	}

	public bool TryEquip(string weaponName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot equip items because you are dead.";
			return false;
		}

		Item? carriedItem = _inventory.Find(item =>
			string.Equals(item.Name, weaponName, StringComparison.OrdinalIgnoreCase));

		if (carriedItem is null)
		{
			message = $"You are not carrying {weaponName}.";
			return false;
		}

		if (carriedItem is not Weapon weapon)
		{
			message = $"The {carriedItem.Name} cannot be equipped as a weapon.";
			return false;
		}

		EquippedWeapon = weapon;
		message = $"You equip the {weapon.Name} (+{weapon.BonusDamage} attack).";
		return true;
	}

	public bool TryUseItem(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot use items because you are dead.";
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

		if (item is Potion potion)
		{
			if (Health >= MaxHealth)
			{
				message = $"You are already at full health ({Health}/{MaxHealth} HP).";
				return false;
			}

			int previousHealth = Health;
			Heal(potion.HealAmount);
			int restored = Health - previousHealth;
			_inventory.RemoveAt(matchIndex);
			message = $"You drink the {potion.Name} and recover {restored} HP ({Health}/{MaxHealth} HP).";
			return true;
		}

		if (item is Lamp)
		{
			return TryTurnOnLamp(itemName, out message);
		}

		message = $"You cannot use the {item.Name} directly.";
		return false;
	}

	public bool TryAttack(string enemyName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot attack because you are dead.";
			return false;
		}

		if (!CurrentRoom.IsLitFor(this))
		{
			message = "It is pitch dark. You cannot see any target to attack.";
			return false;
		}

		Enemy? enemy = CurrentRoom.FindEnemy(enemyName);

		if (enemy is null)
		{
			message = $"There is no {enemyName} to attack here.";
			return false;
		}

		int damage = TotalAttackPower;
		enemy.TakeDamage(damage);

		if (!enemy.IsAlive)
		{
			message = $"You strike the {enemy.Name} for {damage} damage and defeat it!";
			return true;
		}

		TakeDamage(enemy.AttackPower);

		if (!IsAlive)
		{
			message = $"You strike the {enemy.Name} for {damage} damage ({enemy.Health}/{enemy.MaxHealth} HP left). The {enemy.Name} counterattacks for {enemy.AttackPower} damage. You have been slain! Game over.";
			return true;
		}

		message = $"You strike the {enemy.Name} for {damage} damage ({enemy.Health}/{enemy.MaxHealth} HP left). The {enemy.Name} counterattacks for {enemy.AttackPower} damage ({Health}/{MaxHealth} HP left).";
		return true;
	}

    public bool TryOpenContainer(string containerName, out string message)
    {
        if (!IsAlive)
        {
            message = "You cannot open containers because you are dead.";
            return false;
        }

        if (!CurrentRoom.IsLitFor(this))
        {
            message = "It is pitch dark. You cannot see anything to open.";
            return false;
        }

        Item? item = CurrentRoom.FindItem(containerName)
            ?? _inventory.Find(i => string.Equals(i.Name, containerName, StringComparison.OrdinalIgnoreCase));

        if (item is null)
        {
            message = $"There is no {containerName} here.";
            return false;
        }

        if (item is not TreasureChest chest)
        {
            message = $"The {item.Name} cannot be opened.";
            return false;
        }

        if (!chest.TryOpen(_inventory, out Item? reward, out message))
        {
            return false;
        }

        if (reward is not null)
        {
            _inventory.Add(reward);
            if (string.Equals(reward.Name, "Crown of Dawn", StringComparison.OrdinalIgnoreCase))
            {
                HasWon = true;
            }
        }

        return true;
    }

	public bool TryTake(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot take items because you are dead.";
			return false;
		}

		if (!CurrentRoom.IsLitFor(this))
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
			message = "You cannot drop items because you are dead.";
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

		if (ReferenceEquals(EquippedWeapon, item))
		{
			EquippedWeapon = null;
		}

		CurrentRoom.PlaceItem(item);
		_inventory.RemoveAt(matchIndex);
		message = $"You drop the {item.Name}.";
		return true;
	}

	public bool TryTurnOnLamp(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot use items because you are dead.";
			return false;
		}

		if (!TryFindLamp(itemName, out Lamp? lamp, out message))
		{
			return false;
		}

		return lamp!.TurnOn(out message);
	}

	public bool TryTurnOffLamp(string itemName, out string message)
	{
		if (!IsAlive)
		{
			message = "You cannot use items because you are dead.";
			return false;
		}

		if (!TryFindLamp(itemName, out Lamp? lamp, out message))
		{
			return false;
		}

		return lamp!.TurnOff(out message);
	}

	private bool TryFindLamp(string itemName, out Lamp? lamp, out string message)
	{
		Item? carriedItem = _inventory.Find(item =>
			string.Equals(item.Name, itemName, StringComparison.OrdinalIgnoreCase));

		if (carriedItem is not null)
		{
			if (carriedItem is Lamp carriedLamp)
			{
				lamp = carriedLamp;
				message = string.Empty;
				return true;
			}

			lamp = null;
			message = $"The {carriedItem.Name} cannot be turned on or off.";
			return false;
		}

		Item? roomItem = CurrentRoom.FindItem(itemName);

		if (roomItem is not null)
		{
			if (!CurrentRoom.IsLitFor(this))
			{
				lamp = null;
				message = "It is pitch dark. You cannot see anything to use.";
				return false;
			}

            if (roomItem is Lamp roomLamp)
            {
                lamp = roomLamp;
                message = string.Empty;
                return true;
            }

            lamp = null;
            message = $"The {roomItem.Name} cannot be turned on or off.";
            return false;
        }

        lamp = null;
        message = $"There is no {itemName} here or in your inventory.";
        return false;
    }
}
