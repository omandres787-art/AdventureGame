namespace AdventureGame;

public class Lever
{
	public string Name { get; }
	public string Description { get; }
	public bool IsPulled { get; private set; }
	public Door? LinkedDoor { get; }
	public string? UnlocksKeyId { get; }

	public Lever(string name, string description, Door? linkedDoor = null, string? unlocksKeyId = null)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Lever name cannot be blank.", nameof(name));
		}

		Name = name;
		Description = description;
		LinkedDoor = linkedDoor;
		UnlocksKeyId = unlocksKeyId;
	}

	public bool Pull(out string message)
	{
		if (IsPulled)
		{
			message = $"The {Name} has already been pulled.";
			return false;
		}

		IsPulled = true;

		if (LinkedDoor is not null && LinkedDoor.IsLocked && !string.IsNullOrWhiteSpace(UnlocksKeyId))
		{
			Key mechanismKey = new Key(Name, Description, UnlocksKeyId);
			LinkedDoor.TryUnlock(mechanismKey, out _);
			message = $"You pull the {Name}. Somewhere nearby, the {LinkedDoor.Name} clicks open!";
			return true;
		}

		message = $"You pull the {Name}, and it locks into place.";
		return true;
	}
}
