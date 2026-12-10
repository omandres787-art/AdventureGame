using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class DarknessTests
{
	private static (Room Entrance, Room Gallery, Room Cellar, Room Crypt, Player Player, Item Coin) CreateDarknessDungeon()
	{
		var (entrance, gallery, _) = RoomTests.CreateDungeon();
		Room cellar = new Room("Cellar", "A damp cellar lined with empty racks.", isDark: true);
		Room crypt = new Room("Crypt", "A cold stone vault beyond the cellar.", isDark: true);

		gallery.Connect(SOUTH, cellar);
		cellar.Connect(EAST, crypt);

		Item coin = new Item("Old Coin", "A tarnished coin stamped with a forgotten crest.");
		cellar.PlaceItem(coin);

		return (entrance, gallery, cellar, crypt, new Player(entrance), coin);
	}

	[Fact]
	public void Room_DefaultsToLitAndGrueFree()
	{
		Room room = new Room("Hall", "A plain stone hall.");

		Assert.False(room.IsDark);
		Assert.False(room.HasGrue);
	}

	[Fact]
	public void DarkRoom_BlocksExplorationAndTakeWhileAllowingRetreatAndDrop()
	{
		var (_, gallery, cellar, crypt, player, coin) = CreateDarknessDungeon();
		Item ring = new Item("Copper Ring", "A small ring with a dull copper finish.");
		gallery.PlaceItem(ring);

		Assert.True(player.TryMove(EAST, out _));
		Assert.True(player.TryTake("Copper Ring", out _));
		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(cellar, player.CurrentRoom);
		Assert.Same(gallery, player.PreviousRoom);

		Assert.False(player.TryMove(EAST, out string eastMessage));
		Assert.Contains("pitch dark", eastMessage);
		Assert.Same(cellar, player.CurrentRoom);

		Assert.False(player.TryTake("Old Coin", out string takeMessage));
		Assert.Contains("pitch dark", takeMessage);
		Assert.Single(cellar.Items);
		Assert.Same(coin, cellar.Items[0]);

		Assert.True(player.TryDrop("Copper Ring", out _));
		Assert.Equal(2, cellar.Items.Count);
		Assert.Same(ring, cellar.Items[1]);
		Assert.Empty(player.Inventory);

		Assert.True(player.TryMove(NORTH, out _));
		Assert.Same(gallery, player.CurrentRoom);
		Assert.Same(cellar, player.PreviousRoom);

		Assert.True(player.TryMove(SOUTH, out _));
		Assert.Same(cellar, player.CurrentRoom);
		Assert.True(player.CanRetreatInDarkness(gallery));
		Assert.False(player.CanRetreatInDarkness(crypt));
	}

	[Fact]
	public void DarkStartingRoom_HasNoRetreatPath()
	{
		Room cellar = new Room("Cellar", "A damp cellar.", isDark: true);
		Room gallery = new Room("Gallery", "A lit gallery.");
		cellar.Connect(NORTH, gallery);
		Player player = new Player(cellar);

		Assert.Null(player.PreviousRoom);
		Assert.False(player.CanRetreatInDarkness(gallery));
		Assert.False(player.TryMove(NORTH, out _));
		Assert.Same(cellar, player.CurrentRoom);
	}

	[Fact]
	public void ShowRoom_HidesDescriptionExitsAndItemsWhileDark()
	{
		Room cellar = new Room("Cellar", "Secret cellar details.", isDark: true);
		Room gallery = new Room("Gallery", "A lit gallery.");
		cellar.Connect(NORTH, gallery);
		cellar.PlaceItem(new Item("Old Coin", "A tarnished coin."));

		StringWriter output = new StringWriter();
		TextWriter originalOut = Console.Out;

		try
		{
			Console.SetOut(output);
			Program.ShowRoom(cellar);
		}
		finally
		{
			Console.SetOut(originalOut);
		}

		string text = output.ToString();
		Assert.Contains("Cellar: It is pitch dark. You are likely to be eaten by a grue.", text);
		Assert.DoesNotContain("Secret cellar details.", text);
		Assert.DoesNotContain("Gallery", text);
		Assert.DoesNotContain("Old Coin", text);
	}
}
