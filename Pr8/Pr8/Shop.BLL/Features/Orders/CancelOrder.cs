using MediatR;
using Shop.BLL.Common;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

public record CancelOrderCommand(int Id) : IRequest;

public class CancelOrderHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<CancelOrderCommand>
{
    public async Task Handle(CancelOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct, withItems: true);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.New, OrderStatus.Confirmed], OrderStatus.Cancelled);

        if (order.Status == OrderStatus.Confirmed)
        {
            foreach (var item in order.Items)
            {
                item.Product.Stock += item.Quantity;
            }
        }

        order.Status = OrderStatus.Cancelled;
        await db.SaveChangesAsync(ct);
    }
}