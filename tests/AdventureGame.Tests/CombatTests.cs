namespace AdventureGame.Tests;

public class CombatTests
{
	[Fact]
	public void PlayerAndEnemy_InheritFromActorAndExchangeDamageUntilEnemyDefeat()
	{
		Room armory = new Room("Armory", "A stone armory.");
		Enemy goblin = new Enemy("Goblin", "A snarling dungeon goblin.", maxHealth: 12, attackPower: 3);
		armory.AddEnemy(goblin);

		Player player = new Player(armory, maxHealth: 20, attackPower: 5);

		Assert.IsAssignableFrom<Actor>(player);
		Assert.IsAssignableFrom<Actor>(goblin);
		Assert.Equal(20, player.Health);
		Assert.Equal(12, goblin.Health);

		Assert.True(player.TryAttack("Goblin", out string hit1));
		Assert.Contains("5 damage", hit1);
		Assert.Equal(7, goblin.Health);
		Assert.Equal(17, player.Health);

		Assert.True(player.TryAttack("Goblin", out string hit2));
		Assert.Equal(2, goblin.Health);
		Assert.Equal(14, player.Health);

		Assert.True(player.TryAttack("Goblin", out string defeatMessage));
		Assert.Contains("defeat it", defeatMessage);
		Assert.Equal(0, goblin.Health);
		Assert.False(goblin.IsAlive);
		Assert.Equal(14, player.Health);

		Assert.False(player.TryAttack("Goblin", out string alreadyDeadMessage));
		Assert.Contains("no Goblin", alreadyDeadMessage);
	}

	[Fact]
	public void LethalEnemyCounterattack_EndsGameThroughAttackCommand()
	{
		Room armory = new Room("Armory", "A stone armory.");
		Enemy ogre = new Enemy("Ogre", "A massive cave ogre.", maxHealth: 30, attackPower: 25);
		armory.AddEnemy(ogre);

		Player player = new Player(armory, maxHealth: 20, attackPower: 5);
		IReadOnlyList<ICommand> commands = Program.CreateCommands();
		ICommand attack = Program.FindCommand(commands, Program.ATTACK)!;

		Assert.True(attack.Execute(new[] { Program.ATTACK, "OGRE" }, player, out bool shouldQuit));
		Assert.True(shouldQuit);
		Assert.False(player.IsAlive);
		Assert.Equal(0, player.Health);
	}
}
