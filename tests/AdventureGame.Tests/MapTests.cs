using static AdventureGame.Room;

namespace AdventureGame.Tests;

public class MapTests
{
    [Fact]
    public void MapCommand_TracksVisitedRoomsAndHighlightsCurrentLocation()
    {
        var (entrance, gallery, archive) = RoomTests.CreateDungeon();
        Player player = new Player(entrance);
        IReadOnlyList<ICommand> commands = Program.CreateCommands();
        ICommand map = Program.FindCommand(commands, Program.MAP)!;

        Assert.Single(player.VisitedRooms);
        Assert.Contains(entrance, player.VisitedRooms);

        Assert.True(player.TryMove(EAST, out _));
        Assert.Equal(2, player.VisitedRooms.Count);
        Assert.Contains(gallery, player.VisitedRooms);
        Assert.DoesNotContain(archive, player.VisitedRooms);

        StringWriter output = new StringWriter();
        TextWriter originalOut = Console.Out;
        try
        {
            Console.SetOut(output);
            Assert.True(map.Execute(new[] { Program.MAP }, player, out bool shouldQuit));
            Assert.False(shouldQuit);
        }
        finally
        {
            Console.SetOut(originalOut);
        }

        string rendered = output.ToString();
        Assert.Contains("Entrance", rendered);
        Assert.Contains("[Gallery]", rendered);
        Assert.Contains("????????", rendered);
    }
}
