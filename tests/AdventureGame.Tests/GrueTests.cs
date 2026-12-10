using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class GrueTests
{
	[Fact]
	public void Grue_EatsPlayerInDarkLairAndBlocksFurtherActions()
	{
		var (entrance, gallery, archive) = RoomTests.CreateDungeon();
		archive.IsDark = true;
		archive.HasGrue = true;

		Item coin = new Item("Old Coin", "A tarnished coin.");
		gallery.PlaceItem(coin);

		Player player = new Player(entrance);
		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryTake("Old Coin", out _));
		Assert.True(player.TryMove(NORTH, out _));

		Assert.Same(archive, player.CurrentRoom);
		Assert.True(player.IsAlive);

		bool eaten = player.CheckGrue(out string message);

		Assert.True(eaten);
		Assert.False(player.IsAlive);
		Assert.Contains("eaten by a grue", message);
		Assert.False(player.TryMove(SOUTH, out _));
		Assert.False(player.TryTake("Old Coin", out _));
		Assert.False(player.TryDrop("Old Coin", out _));
	}

	[Fact]
	public void LitRoomWithGrue_DoesNotEatPlayer()
	{
		Room archive = new Room("Archive", "A brightly lit archive.", isDark: false, hasGrue: true);
		Player player = new Player(archive);

		bool eaten = player.CheckGrue(out string message);

		Assert.False(eaten);
		Assert.True(player.IsAlive);
		Assert.Equal(string.Empty, message);
	}
}
