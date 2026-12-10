namespace AdventureGame;

public class TreasureChest : Item
{
    public string RequiredKeyId { get; }
    public bool IsLocked { get; private set; }
    public bool IsOpen { get; private set; }
    public Item? Reward { get; private set; }

    public TreasureChest(string name, string description, string requiredKeyId, Item? reward = null, bool isLocked = true)
        : base(name, description)
    {
        if (string.IsNullOrWhiteSpace(requiredKeyId))
        {
            throw new ArgumentException("Required key ID cannot be blank.", nameof(requiredKeyId));
        }

        RequiredKeyId = requiredKeyId;
        Reward = reward;
        IsLocked = isLocked;
    }

    public bool TryOpen(IEnumerable<Item> inventory, out Item? reward, out string message)
    {
        reward = null;

        if (IsOpen)
        {
            message = $"The {Name} is already open.";
            return false;
        }

        if (IsLocked)
        {
            Key? matchingKey = inventory
                .OfType<Key>()
                .FirstOrDefault(key => string.Equals(key.KeyId, RequiredKeyId, StringComparison.OrdinalIgnoreCase));

            if (matchingKey is null)
            {
                message = $"The {Name} is locked. You need the matching key to open it.";
                return false;
            }

            IsLocked = false;
        }

        IsOpen = true;
        reward = Reward;
        Reward = null;

        message = reward is not null
            ? $"You unlock and open the {Name}, revealing the {reward.Name}!"
            : $"You open the {Name}, but it is empty.";
        return true;
    }
}
