using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class LampTests
{
	private static (Room Entrance, Room Gallery, Room Archive, Player Player, Lamp BrassLamp, Item BrassToken) CreateLampDungeon()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		archive.IsDark = true;
		archive.HasGrue = true;

		Lamp brassLamp = new Lamp("Brass Lamp", "A small brass oil lamp.");
		Item brassToken = new Item("Brass Token", "A square brass token.");

		entrance.PlaceItem(brassLamp);
		archive.PlaceItem(brassToken);

		return (entrance, gallery, archive, new Player(entrance), brassLamp, brassToken);
	}

	[Fact]
	public void Lamp_IsAnItemThatStartsUnlitAndChangesState()
	{
		Lamp lamp = new Lamp("Brass Lamp", "A small brass oil lamp.");

		Assert.IsAssignableFrom<Item>(lamp);
		Assert.False(lamp.IsLit);

		Assert.True(lamp.TurnOn(out string onMessage));
		Assert.True(lamp.IsLit);
		Assert.Contains("turn on", onMessage);

		Assert.False(lamp.TurnOn(out string alreadyOnMessage));
		Assert.Contains("already lit", alreadyOnMessage);

		Assert.True(lamp.TurnOff(out string offMessage));
		Assert.False(lamp.IsLit);
		Assert.Contains("turn off", offMessage);

		Assert.False(lamp.TurnOff(out string alreadyOffMessage));
		Assert.Contains("already off", alreadyOffMessage);
	}

	[Fact]
	public void LitLamp_ProtectsFromGrueAndEnablesExplorationAndTake()
	{
		var (entrance, _, archive, player, lamp, token) = CreateLampDungeon();

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));

		Assert.Same(archive, player.CurrentRoom);
		Assert.True(archive.IsLitFor(player));
		Assert.False(player.CheckGrue(out _));
		Assert.True(player.IsAlive);

		Assert.True(player.TryTake("Brass Token", out _));
		Assert.Contains(token, player.Inventory);
		Assert.Empty(archive.Items);

		Assert.True(player.TryMove(SOUTH, out _));
		Assert.True(player.TryMove(WEST, out _));
		Assert.Same(entrance, player.CurrentRoom);
	}

	[Fact]
	public void DroppedLitLamp_IlluminatesRoomAndLeavingLeavesOtherRoomsDark()
	{
		var (_, gallery, archive, player, lamp, token) = CreateLampDungeon();

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryTurnOnLamp("Brass Lamp", out _));
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));

		Assert.True(player.TryDrop("Brass Lamp", out _));
		Assert.True(archive.IsLitFor(player));
		Assert.False(player.CheckGrue(out _));

		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(gallery, player.CurrentRoom);
		Assert.True(archive.IsLitFor(player));

		Assert.True(player.TryMove(NORTH, out _));
		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(player.TryTake("Brass Token", out _));
		Assert.Equal(2, player.Inventory.Count);
	}

	[Fact]
	public void TurningOffLampInDarkGrueRoom_TriggersGrueThroughTurnOffCommand()
	{
		var (_, _, archive, player, _, _) = CreateLampDungeon();
		IReadOnlyList<ICommand> commands = Program.CreateCommands();
		ICommand turnOn = Program.FindCommand(commands, Program.TURN_ON)!;
		ICommand turnOff = Program.FindCommand(commands, Program.TURN_OFF)!;

		Assert.True(player.TryTake("Brass Lamp", out _));
		Assert.True(turnOn.Execute(new[] { Program.TURN_ON, "BRASS", "LAMP" }, player, out bool quitAfterOn));
		Assert.False(quitAfterOn);

		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryMove(NORTH, out _));
		Assert.Same(archive, player.CurrentRoom);

		Assert.True(turnOff.Execute(new[] { Program.TURN_OFF, "BRASS", "LAMP" }, player, out bool quitAfterOff));
		Assert.True(quitAfterOff);
		Assert.False(player.IsAlive);
	}
}
