namespace AdventureGame.Tests;

public class EquipmentTests
{
    [Fact]
    public void EquippingWeapon_IncreasesAttackPowerAndUnequipsWhenDropped()
    {
        Room armory = new Room("Armory", "A stone armory.");
        Weapon sword = new Weapon("Steel Sword", "A balanced steel blade.", bonusDamage: 4);
        Enemy goblin = new Enemy("Goblin", "A snarling dungeon goblin.", maxHealth: 18, attackPower: 3);

        armory.PlaceItem(sword);
        armory.AddEnemy(goblin);

        Player player = new Player(armory, maxHealth: 20, attackPower: 5);
        Assert.Equal(5, player.TotalAttackPower);

        Assert.True(player.TryTake("Steel Sword", out _));
        Assert.True(player.TryEquip("Steel Sword", out string equipMessage));
        Assert.Contains("+4 attack", equipMessage);
        Assert.Same(sword, player.EquippedWeapon);
        Assert.Equal(9, player.TotalAttackPower);

        Assert.True(player.TryAttack("Goblin", out _));
        Assert.Equal(9, goblin.Health);

        Assert.True(player.TryAttack("Goblin", out string defeatMessage));
        Assert.Contains("9 damage", defeatMessage);
        Assert.False(goblin.IsAlive);

        Assert.True(player.TryDrop("Steel Sword", out _));
        Assert.Null(player.EquippedWeapon);
        Assert.Equal(5, player.TotalAttackPower);
    }

    [Fact]
    public void UsingHealingPotion_RestoresHealthUpToMaxAndConsumesPotion()
    {
        Room armory = new Room("Armory", "A stone armory.");
        Potion potion = new Potion("Healing Potion", "A glowing crimson draught.", healAmount: 10);
        armory.PlaceItem(potion);

        Player player = new Player(armory, maxHealth: 20, attackPower: 5);
        Assert.True(player.TryTake("Healing Potion", out _));

        Assert.False(player.TryUseItem("Healing Potion", out string fullMessage));
        Assert.Contains("full health", fullMessage);
        Assert.Single(player.Inventory);

        player.TakeDamage(7);
        Assert.Equal(13, player.Health);

        Assert.True(player.TryUseItem("Healing Potion", out string healMessage));
        Assert.Contains("recover 7 HP", healMessage);
        Assert.Equal(20, player.Health);
        Assert.Empty(player.Inventory);
    }
}
