namespace AdventureGame;

public class Weapon : Item
{
	public int BonusDamage { get; }

	public Weapon(string name, string description, int bonusDamage)
		: base(name, description)
	{
		if (bonusDamage <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(bonusDamage), "Bonus damage must be positive.");
		}

		BonusDamage = bonusDamage;
	}
}
