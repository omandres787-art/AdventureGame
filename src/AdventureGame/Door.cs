namespace AdventureGame;

public class Door
{
	public string Name { get; }
	public string RequiredKeyId { get; }
	public bool IsLocked { get; private set; }

	public Door(string name, string requiredKeyId, bool isLocked = true)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Door name cannot be blank.", nameof(name));
		}

		if (string.IsNullOrWhiteSpace(requiredKeyId))
		{
			throw new ArgumentException("Required key ID cannot be blank.", nameof(requiredKeyId));
		}

		Name = name;
		RequiredKeyId = requiredKeyId;
		IsLocked = isLocked;
	}

	public bool TryUnlock(Key key, out string message)
	{
		ArgumentNullException.ThrowIfNull(key);

		if (!IsLocked)
		{
			message = $"The {Name} is already unlocked.";
			return false;
		}

		if (!string.Equals(key.KeyId, RequiredKeyId, StringComparison.OrdinalIgnoreCase))
		{
			message = $"The {key.Name} does not fit the {Name}.";
			return false;
		}

		IsLocked = false;
		message = $"You unlock the {Name} with the {key.Name}.";
		return true;
	}
}
