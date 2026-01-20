using System.Data;
using StoreDAL.Entities;
using StoreDAL.Enums;

namespace StoreDAL.Data.InitDataFactory;

public class TestDataFactory : AbstractDataFactory
{
    public override Category[] GetCategoryData()
    {
        return
        [
            new Category(1, "Fruits"),
            new Category(2, "Water"),
            new Category(3, "Vegetables"),
            new Category(4, "Seafood"),
            new Category(5, "Meet"),
            new Category(6, "Grocery"),
            new Category(7, "Milk food"),
            new Category(8, "Smartphones"),
            new Category(9, "Laptop"),
            new Category(10, "Photo cameras"),
            new Category(11, "Kitchen accessories"),
            new Category(12, "Spices"),
            new Category(13, "Juice"),
            new Category(14, "Alcohol drinks"),
        ];
    }

    public override CustomerOrder[] GetCustomerOrderData()
    {
        return
        [
            new CustomerOrder(1, "2024-01-15 10:30:00", 2, 1),
            new CustomerOrder(2, "2024-01-16 14:20:00", 2, 4),
            new CustomerOrder(3, "2024-01-17 09:15:00", 2, 6),
        ];
    }

    public override Manufacturer[] GetManufacturerData()
    {
        return
        [
            new Manufacturer(1, "First Manufacturer"),
            new Manufacturer(2, "Second Manufacturer"),
            new Manufacturer(3, "Third Manufacturer"),
            new Manufacturer(4, "Fourth Manufacturer"),
        ];
    }

    public override OrderDetail[] GetOrderDetailData()
    {
        return
        [
            new OrderDetail(1, 1, 1, 10.50m, 5),
            new OrderDetail(2, 1, 2, 5.75m, 3),
            new OrderDetail(3, 2, 3, 8.25m, 2),
            new OrderDetail(4, 2, 4, 2.00m, 10),
            new OrderDetail(5, 3, 5, 4.50m, 4),
            new OrderDetail(6, 3, 6, 3.25m, 6),
        ];
    }

    public override OrderState[] GetOrderStateData()
    {
        return
        [
            new OrderState(1, "New Order"),
            new OrderState(2, "Cancelled by user"),
            new OrderState(3, "Cancelled by administrator"),
            new OrderState(4, "Confirmed"),
            new OrderState(5, "Moved to delivery company"),
            new OrderState(6, "In delivery"),
            new OrderState(7, "Delivered to client"),
            new OrderState(8, "Delivery confirmed by client"),
        ];
    }

    public override Product[] GetProductData()
    {
        return
        [
            new Product(1, 1, 1, "Sweet red apple", 10.50m),
            new Product(2, 2, 2, "Fresh banana", 5.75m),
            new Product(3, 3, 1, "Juicy orange", 8.25m),
            new Product(4, 4, 3, "Pure mineral water", 2.00m),
            new Product(5, 5, 4, "Fresh orange juice", 4.50m),
            new Product(6, 6, 2, "Organic carrot", 3.25m),
            new Product(7, 7, 1, "Ripe tomato", 6.00m),
        ];
    }

    public override ProductTitle[] GetProductTitleData()
    {
        return
        [
            new ProductTitle(1, "Red Apple", 1),
            new ProductTitle(2, "Banana", 1),
            new ProductTitle(3, "Orange", 1),
            new ProductTitle(4, "Mineral Water", 2),
            new ProductTitle(5, "Orange Juice", 13),
            new ProductTitle(6, "Carrot", 3),
            new ProductTitle(7, "Tomato", 3),
        ];
    }

    public override User[] GetUserData()
    {
        return
        [
            new User(1, "System", "User", "admin", "ytrewq", (int)UserRoles.Admin),
            new User(2, "Joe", "Doe", "joedoe", "20041111", (int)UserRoles.Registered),
        ];
    }

    public override UserRole[] GetUserRoleData()
    {
        return Enum
            .GetValues<UserRoles>()
            .Select(r => new UserRole
            {
                Id = (int)r,
                RoleName = r.ToString(),
            }).ToArray();
    }
}
