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
            var result = this.stack.Peek().Show();

            switch (result.Action)
            {
                case MenuActionType.Stay:
                    Console.Clear();
                    break;
                case MenuActionType.Back:
                    Console.Clear();
                    this.stack.Pop();
                    break;
                case MenuActionType.Navigate:
                    Console.Clear();
                    this.stack.Push(result.Target!);
                    break;
                case MenuActionType.Exit:
                    return;
            }
        }
    }
}
