namespace ConsoleApp.MenuCore;

public class MenuNavigator
{
    private readonly Stack<IMenuScreen> stack = new ();

    public MenuNavigator(IMenuScreen root)
    {
        this.stack.Push(root);
    }

    public void Run()
    {
        while (this.stack.Count != 0)
        {
            var result = this.stack.Peek().Draw();

            switch (result.Action)
            {
                case MenuActionType.Stay:
                    break;
                case MenuActionType.Back:
                    this.stack.Pop();
                    break;
                case MenuActionType.Navigate:
                    if (result.Target is IInitializableMenu menu)
                    {
                        menu.Initialize(result.Parameter);
                    }
                    this.stack.Push(result.Target!);
                    break;
                case MenuActionType.Exit:
                    return;
            }
        }
    }
}
