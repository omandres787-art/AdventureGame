using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class PuzzleTests
{
	[Fact]
	public void PullingLinkedLever_UnlocksDoorAndPreventsRepeatPulls()
	{
		var (entrance, gallery, _) = RoomTests.CreateDungeon();
		Room armory = new Room("Armory", "A stone armory lined with empty weapon racks.");
		Door stoneGate = new Door("Stone Gate", "ARMORY-GATE");
		gallery.Connect(SOUTH, armory, stoneGate);

		Lever lever = new Lever(
			"Rusty Lever",
			"An iron lever protruding from the gallery wall.",
			linkedDoor: stoneGate,
			unlocksKeyId: "ARMORY-GATE");
		gallery.AddLever(lever);

		Player player = new Player(entrance);
		Assert.True(player.TryMove(EAST, out _));
		Assert.Same(gallery, player.CurrentRoom);

		Assert.False(player.TryMove(SOUTH, out string lockedMessage));
		Assert.Contains("locked", lockedMessage);

		Assert.False(player.TryPullLever("Bronze Lever", out string missingMessage));
		Assert.Contains("no Bronze Lever", missingMessage);

		Assert.True(player.TryPullLever("Rusty Lever", out string pullMessage));
		Assert.Contains("clicks open", pullMessage);
		Assert.True(lever.IsPulled);
		Assert.False(stoneGate.IsLocked);

		Assert.False(player.TryPullLever("Rusty Lever", out string repeatMessage));
		Assert.Contains("already been pulled", repeatMessage);

		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(armory, player.CurrentRoom);
	}

	[Fact]
	public void PullCommand_CannotPullLeverInDarknessWithoutLitLamp()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		archive.IsDark = true;

		Lever shadowLever = new Lever("Shadow Lever", "A lever hidden in the dark archive.");
		archive.AddLever(shadowLever);

		Lamp lamp = new Lamp("Brass Lamp", "A small brass oil lamp.");
		entrance.PlaceItem(lamp);

		Player player = new Player(entrance);
		IReadOnlyList<ICommand> commands = Program.CreateCommands();
		ICommand pull = Program.FindCommand(commands, Program.PULL)!;

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));
		Assert.Same(archive, player.CurrentRoom);

		Assert.False(pull.Execute(new[] { Program.PULL, "SHADOW", "LEVER" }, player, out bool quitDark));
		Assert.False(quitDark);
		Assert.False(shadowLever.IsPulled);

		Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
		Assert.True(pull.Execute(new[] { Program.PULL, "SHADOW", "LEVER" }, player, out bool quitLit));
		Assert.False(quitLit);
		Assert.True(shadowLever.IsPulled);
	}
}
