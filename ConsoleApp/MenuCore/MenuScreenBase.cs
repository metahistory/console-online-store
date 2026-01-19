namespace ConsoleApp.MenuCore;

public abstract class MenuScreenBase : IMenuScreen
{
    protected readonly UserSession Session;
    protected readonly List<MenuItem> Items = new ();

    protected MenuScreenBase(UserSession session)
    {
        this.Session = session;
    }

    public abstract string Title { get; }

    public MenuResult Show()
    {
        var availableItems = this.Items.Where(i => i.IsAllowed(this.Session.Role)).ToList();

        Console.Clear();
        Console.WriteLine($"=== {this.Title} ===\n");

        for (int i = 0; i < availableItems.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {availableItems[i].Text}");
        }

        Console.WriteLine("\nChoose option:");
        var key = Console.ReadKey(true).Key;

        // Custom hotkeys
        var customItem = availableItems.FirstOrDefault(i => i.CustomKey == key);

        if (customItem != null)
        {
            return customItem.Action();
        }

        // Auto numeric hotkeys
        if (key >= ConsoleKey.D1 && key <= ConsoleKey.D9)
        {
            int index = key - ConsoleKey.D1;
            if (index < availableItems.Count)
            {
                return availableItems[index].Action();
            }
        }

        return MenuResult.Stay();
    }
}
