using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

internal static class OrderAccess
{
    public static Task<int?> FindCurrentCustomerIdAsync(AppDbContext db, ICurrentUser user, CancellationToken ct) =>
        db.Customers
            .Where(c => c.UserId == user.UserId)
            .Select(c => (int?)c.Id)
            .FirstOrDefaultAsync(ct);

    public static async Task<int?> GetOwnCustomerIdAsync(AppDbContext db, ICurrentUser user, CancellationToken ct)
    {
        if (user.IsStaff())
        {
            return null;
        }

        return await FindCurrentCustomerIdAsync(db, user, ct)
            ?? throw new ForbiddenException("Обліковий запис не має профілю клієнта");
    }

    public static async Task EnsureOwnerAsync(AppDbContext db, ICurrentUser user, int customerId, CancellationToken ct)
    {
        var own = await GetOwnCustomerIdAsync(db, user, ct);
        if (own is not null && own != customerId)
        {
            throw new ForbiddenException("Замовлення належить іншому клієнту");
        }
    }

    public static async Task<Order> FindOrderAsync(
        AppDbContext db, ICurrentUser user, int id, CancellationToken ct, bool withItems = false)
    {
        IQueryable<Order> query = db.Orders;
        if (withItems)
        {
            query = query.Include(o => o.Items).ThenInclude(i => i.Product);
        }

        var order = await query.FirstOrDefaultAsync(o => o.Id == id, ct)
            ?? throw new NotFoundException("Замовлення", id);
        await EnsureOwnerAsync(db, user, order.CustomerId, ct);
        return order;
    }

    public static void EnsureItemsEditable(Order order)
    {
        if (order.Status != OrderStatus.New)
        {
            throw new ConflictException(
                $"Позиції можна змінювати лише в замовленні зі статусом New, поточний статус — {order.Status}");
        }
    }

    public static void EnsureCanChangeStatus(Order order, OrderStatus[] allowedFrom, OrderStatus to)
    {
        if (!allowedFrom.Contains(order.Status))
        {
            throw new ConflictException($"Перехід {order.Status} → {to} недопустимий");
        }
    }

    public static async Task<OrderItem> FindItemAsync(AppDbContext db, int orderId, int lineId, CancellationToken ct) =>
        await db.OrderItems
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == lineId && i.OrderId == orderId, ct)
        ?? throw new NotFoundException("Позиція замовлення", lineId);

    public static void EnsureEnoughStock(Product product, int quantity)
    {
        if (quantity > product.Stock)
        {
            throw new BusinessRuleException(
                $"Залишок товару «{product.Name}»: {product.Stock}, запитано {quantity}");
        }
    }

    public static async Task<PagedResult<OrderListItemDto>> QueryOrdersAsync(
        AppDbContext db, OrderQuery query, int? customerId, CancellationToken ct)
    {
        IQueryable<Order> orders = db.Orders;

        if (query.Status is not null)
        {
            orders = orders.Where(o => o.Status == query.Status);
        }

        if (customerId is not null)
        {
            orders = orders.Where(o => o.CustomerId == customerId);
        }

        orders = query.Desc
            ? orders.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id)
            : orders.OrderBy(o => o.CreatedAt).ThenBy(o => o.Id);

        return await orders
            .Select(o => new OrderListItemDto(
                o.Id, o.Customer.FullName, o.CreatedAt, o.Status,
                o.Items.Count,
                o.Items.Sum(i => i.Quantity * i.UnitPrice)))
            .ToPagedResultAsync(query, ct);
    }

    public static async Task<OrderDetailsDto?> LoadDetailsAsync(AppDbContext db, int id, CancellationToken ct) =>
        await db.Orders
            .Where(o => o.Id == id)
            .Select(o => new OrderDetailsDto(
                o.Id, o.CustomerId, o.Customer.FullName, o.CreatedAt, o.Status,
                o.Items
                    .OrderBy(i => i.Id)
                    .Select(i => new OrderItemDto(
                        i.Id, i.ProductId, i.Product.Name, i.Quantity, i.UnitPrice,
                        i.Quantity * i.UnitPrice))
                    .ToList(),
                o.Items.Sum(i => i.Quantity * i.UnitPrice)))
            .FirstOrDefaultAsync(ct);
}