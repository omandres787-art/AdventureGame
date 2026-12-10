using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class VictoryTests
{
    [Fact]
    public void OpeningReliquaryChestWithMatchingKey_GrantsCrownOfDawnAndTriggersVictory()
    {
        Room vault = new Room("Vault", "A stone vault housing an iron-bound reliquary.");
        Item crown = new Item("Crown of Dawn", "An ancient golden crown set with a radiant sunstone.");
        TreasureChest chest = new TreasureChest(
            "Reliquary Chest",
            "An iron-bound chest resting on a stone pedestal.",
            requiredKeyId: "CHEST-KEY",
            reward: crown);
        Key wrongKey = new Key("Iron Key", "A heavy iron key.", "VAULT-KEY");
        Key chestKey = new Key("Chest Key", "A slender golden key.", "CHEST-KEY");

        vault.PlaceItem(chest);
        vault.PlaceItem(wrongKey);
        vault.PlaceItem(chestKey);

        Player player = new Player(vault);
        IReadOnlyList<ICommand> commands = Program.CreateCommands();
        ICommand open = Program.FindCommand(commands, Program.OPEN)!;

        Assert.False(open.Execute(new[] { Program.OPEN, "RELIQUARY", "CHEST" }, player, out bool quitLocked));
        Assert.False(quitLocked);
        Assert.True(chest.IsLocked);
        Assert.False(player.HasWon);

        Assert.True(player.TryTake("Iron Key", out _));
        Assert.False(open.Execute(new[] { Program.OPEN, "RELIQUARY", "CHEST" }, player, out bool quitWrongKey));
        Assert.False(quitWrongKey);
        Assert.True(chest.IsLocked);

        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(open.Execute(new[] { Program.OPEN, "RELIQUARY", "CHEST" }, player, out bool quitVictory));
        Assert.True(quitVictory);
        Assert.False(chest.IsLocked);
        Assert.True(chest.IsOpen);
        Assert.True(player.HasWon);
        Assert.Contains(crown, player.Inventory);
    }

    [Fact]
    public void CompleteCapstoneScenario_WinsDungeonFromEntranceToVault()
    {
        Room entrance = new Room("Entrance", "Entrance.");
        Room gallery = new Room("Gallery", "Gallery.");
        Room archive = new Room("Archive", "Archive.", isDark: true, hasGrue: true);
        Room vault = new Room("Vault", "Vault.");
        Room armory = new Room("Armory", "Armory.");

        Door ironDoor = new Door("Iron Door", "VAULT-KEY");
        Door stoneGate = new Door("Stone Gate", "ARMORY-GATE");

        entrance.Connect(EAST, gallery);
        gallery.Connect(NORTH, archive);
        archive.Connect(EAST, vault, ironDoor);
        gallery.Connect(SOUTH, armory, stoneGate);

        gallery.AddLever(new Lever("Rusty Lever", "Lever.", linkedDoor: stoneGate, unlocksKeyId: "ARMORY-GATE"));
        armory.AddEnemy(new Enemy("Goblin", "Goblin.", maxHealth: 12, attackPower: 3));

        entrance.PlaceItem(new Lamp("Brass Lamp", "Lamp."));
        archive.PlaceItem(new Key("Iron Key", "Iron Key.", "VAULT-KEY"));
        armory.PlaceItem(new Weapon("Steel Sword", "Sword.", bonusDamage: 4));
        armory.PlaceItem(new Potion("Healing Potion", "Potion.", healAmount: 10));
        armory.PlaceItem(new Key("Chest Key", "Chest Key.", "CHEST-KEY"));
        vault.PlaceItem(new TreasureChest("Reliquary Chest", "Chest.", "CHEST-KEY", new Item("Crown of Dawn", "Crown.")));

        Player player = new Player(entrance);

        Assert.True(player.TryTake("Brass Lamp", out _));
        Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
        Assert.True(player.TryMove(EAST, out _));
        Assert.True(player.TryPullLever("Rusty Lever", out _));
        Assert.True(player.TryMove(SOUTH, out _));
        Assert.True(player.TryTake("Steel Sword", out _));
        Assert.True(player.TryEquip("Steel Sword", out _));
        Assert.True(player.TryAttack("Goblin", out _));
        Assert.True(player.TryAttack("Goblin", out _));
        Assert.True(player.TryTake("Healing Potion", out _));
        Assert.True(player.TryUseItem("Healing Potion", out _));
        Assert.True(player.TryTake("Chest Key", out _));
        Assert.True(player.TryMove(NORTH, out _));
        Assert.True(player.TryMove(NORTH, out _));
        Assert.False(player.CheckGrue(out _));
        Assert.True(player.TryTake("Iron Key", out _));
        Assert.True(player.TryUnlockDoor(EAST, out _));
        Assert.True(player.TryMove(EAST, out _));
        Assert.True(player.TryOpenContainer("Reliquary Chest", out _));
        Assert.True(player.HasWon);
    }
}
