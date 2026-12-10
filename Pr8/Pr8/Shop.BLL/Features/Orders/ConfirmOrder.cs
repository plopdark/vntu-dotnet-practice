using MediatR;
using Shop.BLL.Common;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

public record ConfirmOrderCommand(int Id) : IRequest;

public class ConfirmOrderHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<ConfirmOrderCommand>
{
    public async Task Handle(ConfirmOrderCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.Id, ct, withItems: true);
        OrderAccess.EnsureCanChangeStatus(order, [OrderStatus.New], OrderStatus.Confirmed);

        if (order.Items.Count == 0)
        {
            throw new BusinessRuleException("Не можна підтвердити замовлення без позицій");
        }

        foreach (var item in order.Items)
        {
            OrderAccess.EnsureEnoughStock(item.Product, item.Quantity);
            item.Product.Stock -= item.Quantity;
        }

        order.Status = OrderStatus.Confirmed;
        await db.SaveChangesAsync(ct);  
    }
}