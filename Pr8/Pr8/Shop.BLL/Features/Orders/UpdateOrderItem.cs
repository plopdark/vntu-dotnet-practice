using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Orders;

public record UpdateOrderItemCommand(int OrderId, int LineId, UpdateOrderItemDto Dto) : IRequest;

public class UpdateOrderItemHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<UpdateOrderItemCommand>
{
    public async Task Handle(UpdateOrderItemCommand request, CancellationToken ct)
    {
        var order = await OrderAccess.FindOrderAsync(db, user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var item = await OrderAccess.FindItemAsync(db, order.Id, request.LineId, ct);
        OrderAccess.EnsureEnoughStock(item.Product, request.Dto.Quantity);

        item.Quantity = request.Dto.Quantity;
        await db.SaveChangesAsync(ct);
    }
}