namespace ConsoleApp;

public class UserSession
{
    public UserRole Role { get; private set; } = UserRole.Guest;

    public void Login(UserRole role) => this.Role = role;

    public void Logout() => this.Role = UserRole.Guest;
}
