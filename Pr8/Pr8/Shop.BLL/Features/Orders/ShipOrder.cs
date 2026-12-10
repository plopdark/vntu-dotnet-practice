using MediatR;
using Shop.BLL.Common;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

public record ShipOrderCommand(int Id) : IRequest;

public class ShipOrderHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<ShipOrderCommand>
{
    public async Task Handle(ShipOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.Confirmed], OrderStatus.Shipped);

        order.Status = OrderStatus.Shipped;
        await db.SaveChangesAsync(ct);
    }
}