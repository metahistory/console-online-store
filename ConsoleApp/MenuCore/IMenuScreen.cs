namespace ConsoleApp.MenuCore;

public interface IMenuScreen
{
    string Title { get; }

    MenuResult Draw();
}
