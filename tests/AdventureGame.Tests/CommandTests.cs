using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class CommandTests
{
    private static (Room Entrance, Room Gallery, Room Archive, Player Player, Item Coin, Item Ring) CreateCommandDungeon()
    {
        var (entrance, gallery, archive) = RoomTests.CreateDungeon();
        archive.IsDark = true;
        archive.HasGrue = true;

        Item coin = new Item("Old Coin", "A tarnished coin.");
        Item ring = new Item("Copper Ring", "A copper ring.");
        gallery.PlaceItem(coin);
        gallery.PlaceItem(ring);

        return (entrance, gallery, archive, new Player(entrance), coin, ring);
    }

    [Fact]
    public void CreateCommands_RegistersAllSixCommandsWithDistinctNames()
    {
        IReadOnlyList<ICommand> commands = Program.CreateCommands();

        Assert.Equal(15, commands.Count);
        Assert.Equal(
            new[] { Program.GO, Program.LOOK, Program.TAKE, Program.DROP, Program.INVENTORY, Program.TURN_ON, Program.TURN_OFF, Program.UNLOCK, Program.PULL, Program.ATTACK, Program.EQUIP, Program.USE, Program.OPEN, Program.MAP, Program.QUIT },
            commands.Select(command => command.Name));
        Assert.Same(commands[0], Program.FindCommand(commands, Program.GO));
        Assert.Same(commands[14], Program.FindCommand(commands, Program.QUIT));
        Assert.Null(Program.FindCommand(commands, "DANCE"));
    }

    [Fact]
    public void GoLookTakeDropInventoryAndQuit_ExecuteThroughTheCommandInterface()
    {
        var (_, gallery, _, player, coin, ring) = CreateCommandDungeon();
        IReadOnlyList<ICommand> commands = Program.CreateCommands();

        ICommand go = Program.FindCommand(commands, Program.GO)!;
        ICommand look = Program.FindCommand(commands, Program.LOOK)!;
        ICommand take = Program.FindCommand(commands, Program.TAKE)!;
        ICommand drop = Program.FindCommand(commands, Program.DROP)!;
        ICommand inventory = Program.FindCommand(commands, Program.INVENTORY)!;
        ICommand quit = Program.FindCommand(commands, Program.QUIT)!;

        Assert.True(go.Execute(new[] { Program.GO, EAST }, player, out bool quitAfterGo));
        Assert.False(quitAfterGo);
        Assert.Same(gallery, player.CurrentRoom);

        Assert.True(look.Execute(new[] { Program.LOOK }, player, out bool quitAfterLook));
        Assert.False(quitAfterLook);

        Assert.True(take.Execute(new[] { Program.TAKE, "OLD", "COIN" }, player, out bool quitAfterTake));
        Assert.False(quitAfterTake);
        Assert.Same(coin, player.Inventory[0]);
        Assert.Same(ring, gallery.Items[0]);

        Assert.True(inventory.Execute(new[] { Program.INVENTORY }, player, out bool quitAfterInventory));
        Assert.False(quitAfterInventory);

        Assert.True(drop.Execute(new[] { Program.DROP, "OLD", "COIN" }, player, out bool quitAfterDrop));
        Assert.False(quitAfterDrop);
        Assert.Empty(player.Inventory);
        Assert.Same(coin, gallery.Items[1]);

        Assert.True(quit.Execute(new[] { Program.QUIT }, player, out bool quitAfterQuit));
        Assert.True(quitAfterQuit);
    }

    [Fact]
    public void InvalidCommandArguments_FailCleanlyWithoutQuitting()
    {
        var (entrance, _, _, player, _, _) = CreateCommandDungeon();
        IReadOnlyList<ICommand> commands = Program.CreateCommands();

        Assert.False(Program.FindCommand(commands, Program.GO)!.Execute(new[] { Program.GO }, player, out bool quitGo));
        Assert.False(quitGo);
        Assert.Same(entrance, player.CurrentRoom);

        Assert.False(Program.FindCommand(commands, Program.LOOK)!.Execute(new[] { Program.LOOK, EAST }, player, out bool quitLook));
        Assert.False(quitLook);

        Assert.False(Program.FindCommand(commands, Program.TAKE)!.Execute(new[] { Program.TAKE }, player, out bool quitTake));
        Assert.False(quitTake);

        Assert.False(Program.FindCommand(commands, Program.DROP)!.Execute(new[] { Program.DROP }, player, out bool quitDrop));
        Assert.False(quitDrop);

        Assert.False(Program.FindCommand(commands, Program.INVENTORY)!.Execute(new[] { Program.INVENTORY, "ALL" }, player, out bool quitInventory));
        Assert.False(quitInventory);

        Assert.False(Program.FindCommand(commands, Program.QUIT)!.Execute(new[] { Program.QUIT, "NOW" }, player, out bool quitQuit));
        Assert.False(quitQuit);
    }

    [Fact]
    public void GoCommand_IntoDarkGrueLairRequestsQuit()
    {
        var (_, _, archive, player, _, _) = CreateCommandDungeon();
        ICommand go = Program.FindCommand(Program.CreateCommands(), Program.GO)!;

        Assert.True(go.Execute(new[] { Program.GO, EAST }, player, out bool quitAfterGallery));
        Assert.False(quitAfterGallery);

        Assert.True(go.Execute(new[] { Program.GO, NORTH }, player, out bool quitAfterArchive));
        Assert.True(quitAfterArchive);
        Assert.Same(archive, player.CurrentRoom);
        Assert.False(player.IsAlive);
    }
}
