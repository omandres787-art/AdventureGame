namespace AdventureGame;

public class Key : Item
{
	public string KeyId { get; }

	public Key(string name, string description, string keyId)
		: base(name, description)
	{
		if (string.IsNullOrWhiteSpace(keyId))
		{
			throw new ArgumentException("Key ID cannot be blank.", nameof(keyId));
		}

		KeyId = keyId;
	}
}
