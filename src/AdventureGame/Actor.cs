namespace AdventureGame;

public abstract class Actor
{
	public string Name { get; }
	public int MaxHealth { get; }
	public int Health { get; protected set; }
	public int AttackPower { get; }
	public bool IsAlive => Health > 0;

	protected Actor(string name, int maxHealth, int attackPower)
	{
		if (string.IsNullOrWhiteSpace(name))
		{
			throw new ArgumentException("Actor name cannot be blank.", nameof(name));
		}

		if (maxHealth <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(maxHealth), "Max health must be positive.");
		}

		if (attackPower < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(attackPower), "Attack power cannot be negative.");
		}

		Name = name;
		MaxHealth = maxHealth;
		Health = maxHealth;
		AttackPower = attackPower;
	}

	public virtual void TakeDamage(int amount)
	{
		if (amount < 0)
		{
			throw new ArgumentOutOfRangeException(nameof(amount), "Damage cannot be negative.");
		}

		Health = Math.Max(0, Health - amount);
	}
}
