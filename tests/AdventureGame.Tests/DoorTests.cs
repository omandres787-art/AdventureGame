using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class DoorTests
{
	private static (Room Entrance, Room Gallery, Room Archive, Room Vault, Door IronDoor, Key IronKey, Player Player) CreateDoorDungeon()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		archive.IsDark = true;
		archive.HasGrue = true;

		Room vault = new Room("Vault", "A stone vault housing an iron-bound reliquary.");
		Door ironDoor = new Door("Iron Door", "VAULT-KEY");
		archive.Connect(EAST, vault, ironDoor);

		Lamp lamp = new Lamp("Brass Lamp", "A small brass oil lamp.");
		Key ironKey = new Key("Iron Key", "A heavy iron key.", "VAULT-KEY");

		entrance.PlaceItem(lamp);
		archive.PlaceItem(ironKey);

		return (entrance, gallery, archive, vault, ironDoor, ironKey, new Player(entrance));
	}

	[Fact]
	public void Door_RequiresMatchingKeyAndSharesStateAcrossRooms()
	{
		var (_, _, archive, vault, ironDoor, ironKey, _) = CreateDoorDungeon();
		Key copperKey = new Key("Copper Key", "A small copper key.", "OTHER-KEY");

		Assert.IsAssignableFrom<Item>(ironKey);
		Assert.Same(ironDoor, archive.GetDoor(EAST));
		Assert.Same(ironDoor, vault.GetDoor(WEST));
		Assert.True(ironDoor.IsLocked);

		Assert.False(ironDoor.TryUnlock(copperKey, out string wrongKeyMessage));
		Assert.Contains("does not fit", wrongKeyMessage);
		Assert.True(ironDoor.IsLocked);

		Assert.True(ironDoor.TryUnlock(ironKey, out string unlockMessage));
		Assert.Contains("unlock the Iron Door", unlockMessage);
		Assert.False(ironDoor.IsLocked);
		Assert.False(vault.GetDoor(WEST)!.IsLocked);

		Assert.False(ironDoor.TryUnlock(ironKey, out string alreadyUnlockedMessage));
		Assert.Contains("already unlocked", alreadyUnlockedMessage);
	}

	[Fact]
	public void LockedDoor_BlocksMovementUntilUnlockedWithMatchingKey()
	{
		var (_, _, archive, vault, _, _, player) = CreateDoorDungeon();
		Key copperKey = new Key("Copper Key", "A small copper key.", "OTHER-KEY");
		archive.PlaceItem(copperKey);

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));
		Assert.Same(archive, player.CurrentRoom);

		Assert.False(player.TryMove(EAST, out string blockedMessage));
		Assert.Contains("Iron Door", blockedMessage);
		Assert.Contains("locked", blockedMessage);
		Assert.Same(archive, player.CurrentRoom);

		Assert.False(player.TryUnlockDoor(EAST, out string noKeyMessage));
		Assert.Contains("do not have a key", noKeyMessage);

		Assert.True(player.TryTake("Copper Key", out _));
		Assert.False(player.TryUnlockDoor(EAST, out string wrongKeyMessage));
		Assert.Contains("None of your keys fit", wrongKeyMessage);

		Assert.True(player.TryTake("Iron Key", out _));
		Assert.True(player.TryUnlockDoor(EAST, out string unlockMessage));
		Assert.Contains("unlock the Iron Door", unlockMessage);

		Assert.True(player.TryMove(EAST, out _));
		Assert.Same(vault, player.CurrentRoom);

		Assert.True(player.TryMove(WEST, out _));
		Assert.Same(archive, player.CurrentRoom);
	}

	[Fact]
	public void UnlockCommand_DispatchesThroughCommandRegistry()
	{
		var (_, _, archive, vault, _, _, player) = CreateDoorDungeon();
		IReadOnlyList<ICommand> commands = Program.CreateCommands();
		ICommand unlock = Program.FindCommand(commands, Program.UNLOCK)!;

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));
		Assert.True(player.TryTake("Iron Key", out _));

		Assert.False(unlock.Execute(new[] { Program.UNLOCK }, player, out bool quitInvalid));
		Assert.False(quitInvalid);

		Assert.True(unlock.Execute(new[] { Program.UNLOCK, EAST }, player, out bool quitUnlock));
		Assert.False(quitUnlock);
		Assert.False(archive.GetDoor(EAST)!.IsLocked);

		Assert.True(player.TryMove(EAST, out _));
		Assert.Same(vault, player.CurrentRoom);
	}
}
