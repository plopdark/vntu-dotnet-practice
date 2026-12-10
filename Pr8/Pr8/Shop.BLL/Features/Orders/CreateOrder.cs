using System.ComponentModel.DataAnnotations;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Orders;

public record CreateOrderCommand(CreateOrderDto Dto) : IRequest<OrderDetailsDto>;

public class CreateOrderHandler(AppDbContext db, ICurrentUser user, TimeProvider time)
    : IRequestHandler<CreateOrderCommand, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var customerId = await OrderAccess.GetOwnCustomerIdAsync(db, user, ct)
                         ?? request.Dto.CustomerId
                         ?? throw new ValidationException("Вкажіть клієнта (customerId)");

        if (!await db.Customers.AnyAsync(c => c.Id == customerId, ct))
        {
            throw new NotFoundException("Клієнт", customerId);
        }

        var order = new Order
        {
            CustomerId = customerId,
            CreatedAt = time.GetUtcNow().UtcDateTime,
            Status = OrderStatus.New,
        };
        db.Orders.Add(order);
        await db.SaveChangesAsync(ct);

        return (await OrderAccess.LoadDetailsAsync(db, order.Id, ct))!;
    }
}