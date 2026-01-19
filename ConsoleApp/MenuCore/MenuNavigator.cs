namespace ConsoleApp.MenuCore;

public class MenuNavigator
{
    private readonly Stack<IMenuScreen> _stack = new ();

    public MenuNavigator(IMenuScreen root)
    {
        _stack.Push(root);
    }

    public void Run()
    {
        while (_stack.Any())
        {
            var result = _stack.Peek().Show();

            switch (result.Action)
            {
                case MenuActionType.Stay:
                    break;
                case MenuActionType.Back:
                    _stack.Pop();
                    break;
                case MenuActionType.Navigate:
                    _stack.Push(result.Target!);
                    break;
                case MenuActionType.Exit:
                    return;
            }
        }
    }
}
