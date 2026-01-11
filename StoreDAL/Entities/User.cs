using System.ComponentModel.DataAnnotations.Schema;

namespace StoreDAL.Entities;

[Table("users")]
public class User : BaseEntity
{
    public User()
        : base()
    {
    }

    public User(int id, string name, string lastName, string login, string password, int roleId)
        : base(id)
    {
        this.Name = name;
        this.LastName = lastName;
        this.Login = login;
        this.Password = password;
        this.RoleId = roleId;
    }

    [Column("first_name")]
    public string Name { get; set; }

    [Column("last_name")]
    public string LastName { get; set; }

    [Column("login")]
    public string Login { get; set; }

    [Column("Password")]
    public string Password { get; set; }

    [Column("user_role_id")]
    [ForeignKey(nameof(Role))]
    public int RoleId { get; set; }

    public UserRole Role { get; set; }

    // TODO: add foreign
    public virtual IList<CustomerOrder> Order { get; set; }
}
