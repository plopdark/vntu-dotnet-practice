using Moq;
using Shop.BLL.Common;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Tests.Helpers;

public static class TestData
{
    private static int _counter;

    public static Product AddProduct(AppDbContext db, int stock = 10, decimal price = 100m)
    {
        var n = Interlocked.Increment(ref _counter);
        var product = new Product
        {
            Category = new Category { Name = $"Категорія {n}" },
            Sku = $"SKU-{n:D4}",
            Name = $"Товар {n}",
            Price = price,
            Stock = stock,
        };
        db.Products.Add(product);
        return product;
    }

    public static Customer AddCustomer(AppDbContext db, int? userId = null)
    {
        var n = Interlocked.Increment(ref _counter);
        var customer = new Customer
        {
            FullName = $"Клієнт {n}",
            Phone = "+380000000000",
            DeliveryAddress = "м. Вінниця",
        };

        if (userId is not null)
        {
            var role = db.Roles.Local.First(r => r.Name == RoleNames.Customer);
            customer.User = new User
            {
                Id = userId.Value,
                Email = $"user{userId}@test.com",
                PasswordHash = "hash",
                Role = role,
                CreatedAt = new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc),
            };
        }

        db.Customers.Add(customer);
        return customer;
    }

    public static Order AddOrder(AppDbContext db, Customer customer, OrderStatus status = OrderStatus.New)
    {
        var order = new Order
        {
            Customer = customer,
            Status = status,
            CreatedAt = new DateTime(2026, 12, 10, 12, 0, 0, DateTimeKind.Utc),
        };
        db.Orders.Add(order);
        return order;
    }

    public static OrderItem AddItem(AppDbContext db, Order order, Product product, int quantity)
    {
        var item = new OrderItem
        {
            Order = order,
            Product = product,
            Quantity = quantity,
            UnitPrice = product.Price,
        };
        db.OrderItems.Add(item);
        return item;
    }

    public static ICurrentUser CurrentUser(int userId, string role)
    {
        var mock = new Mock<ICurrentUser>();
        mock.Setup(u => u.UserId).Returns(userId);
        mock.Setup(u => u.Role).Returns(role);
        return mock.Object;
    }
}
