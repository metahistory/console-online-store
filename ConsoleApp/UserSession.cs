using StoreBLL.Models;
using StoreDAL.Enums;

namespace ConsoleApp;

public class UserSession
{
    public UserModel? User { get; private set; }

    public UserRoles Role => this.User == null ? UserRoles.Guest : (UserRoles)this.User.RoleId;

    public void Login(UserModel user) => this.User = user;

    public void Logout() => this.User = null;
}
