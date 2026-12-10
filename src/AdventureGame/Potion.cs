namespace AdventureGame;

public class Potion : Item
{
	public int HealAmount { get; }

	public Potion(string name, string description, int healAmount)
		: base(name, description)
	{
		if (healAmount <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(healAmount), "Heal amount must be positive.");
		}

		HealAmount = healAmount;
	}
}
