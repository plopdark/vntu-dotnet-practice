using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

public record AddOrderItemCommand(int OrderId, AddOrderItemDto Dto) : IRequest<OrderItemDto>;

public class AddOrderItemHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<AddOrderItemCommand, OrderItemDto>
{
    public async Task<OrderItemDto> Handle(AddOrderItemCommand request, CancellationToken ct)
    {
        var dto = request.Dto;

        var order = await OrderAccess.FindOrderAsync(db, user, request.OrderId, ct);
        OrderAccess.EnsureItemsEditable(order);

        var product = await db.Products.FindAsync([dto.ProductId], ct)
                      ?? throw new NotFoundException("Товар", dto.ProductId);

        if (await db.OrderItems.AnyAsync(i => i.OrderId == order.Id && i.ProductId == product.Id, ct))
        {
            throw new ConflictException($"Товар «{product.Name}» уже є в замовленні");
        }

        OrderAccess.EnsureEnoughStock(product, dto.Quantity);

        var item = new OrderItem
        {
            OrderId = order.Id,
            ProductId = product.Id,
            Quantity = dto.Quantity,
            UnitPrice = product.Price,
        };
        db.OrderItems.Add(item);
        await db.SaveChangesAsync(ct);

        return new OrderItemDto(item.Id, product.Id, product.Name, item.Quantity, item.UnitPrice,
            item.Quantity * item.UnitPrice);
    }
}