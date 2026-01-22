namespace ConsoleApp.MenuCore;

public abstract class AbstractMenu : IMenuScreen
{
    protected readonly UserSession Session;

    protected List<MenuItem> Items { get; set; } = new List<MenuItem>();

    protected AbstractMenu(UserSession session)
    {
        this.Session = session;
    }

    public abstract string Title { get; }


    public virtual MenuResult Draw()
    {
        Console.Clear();
        this.Items.Clear();

        this.Load();

        Console.WriteLine(this.Title);

        var availableItems = this.Items.Where(i => i.IsAllowed(this.Session.Role)).ToList();

        this.RenderItems(availableItems);

        var key = this.ReadInput();

        return this.ResolveInput(availableItems, key);
    }

    protected abstract void Load();

    protected virtual void RenderItems(IReadOnlyList<MenuItem> items)
    {
        for (int i = 0; i < items.Count; i++)
        {
            var item = items[i];
            var prefix = item.CustomKey == null
                ? $"{i + 1}. "
                : $"<{item.CustomKey}> ";

            Console.WriteLine($"{prefix}{item.Text}");
        }
    }

    protected virtual ConsoleKey ReadInput()
    {
        return Console.ReadKey(true).Key;
    }

    protected virtual MenuResult ResolveInput(IReadOnlyList<MenuItem> items, ConsoleKey key)
    {
        var customItem = this.ResolveCustomKey(items, key);
        if (customItem != null)
        {
            return customItem.Action();
        }

        var numericItem = this.ResolveNumericKey(items, key);
        if (numericItem != null)
        {
            return numericItem.Action();
        }

        return MenuResult.Stay();
    }

    protected virtual MenuItem? ResolveCustomKey(IReadOnlyList<MenuItem> items, ConsoleKey key)
    {
        return items.FirstOrDefault(i => i.CustomKey == key);
    }

    protected virtual MenuItem? ResolveNumericKey(IReadOnlyList<MenuItem> items, ConsoleKey key)
    {
        if (key < ConsoleKey.D1 || key > ConsoleKey.D9)
        {
            return null;
        }

        int index = key - ConsoleKey.D1;
        return index < items.Count ? items[index] : null;
    }
}
