namespace AdventureGame;

public class MapCommand : ICommand
{
    public string Name => Program.MAP;

    public bool Execute(string[] words, Player player, out bool shouldQuit)
    {
        shouldQuit = false;

        if (words.Length != 1)
        {
            Console.WriteLine($"{Name} takes no arguments.");
            return false;
        }

        Program.ShowMap(player);
        return true;
    }
}
