namespace AdventureGame;

public class Enemy : Actor
{
	public string Description { get; }

	public Enemy(string name, string description, int maxHealth = 12, int attackPower = 3)
		: base(name, maxHealth, attackPower)
	{
		Description = description;
	}
}
