namespace AdventureGame;

public class OpenCommand : ICommand
{
    public string Name => Program.OPEN;

    public bool Execute(string[] words, Player player, out bool shouldQuit)
    {
        shouldQuit = false;

        if (words.Length < 2)
        {
            Console.WriteLine($"Use {Name} followed by a container name.");
            return false;
        }

        string targetName = string.Join(" ", words, 1, words.Length - 1);
        bool opened = player.TryOpenContainer(targetName, out string message);
        Console.WriteLine(message);

        if (player.HasWon)
        {
            Console.WriteLine("Congratulations! You claimed the Crown of Dawn and conquered the dungeon!");
            shouldQuit = true;
        }

        return opened;
    }
}
