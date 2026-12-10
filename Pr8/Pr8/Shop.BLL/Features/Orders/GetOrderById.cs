using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Orders;

public record GetOrderByIdQuery(int Id) : IRequest<OrderDetailsDto>;

public class GetOrderByIdHandler(AppDbContext db, ICurrentUser user) : IRequestHandler<GetOrderByIdQuery, OrderDetailsDto>
{
    public async Task<OrderDetailsDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var order = await OrderAccess.LoadDetailsAsync(db, request.Id, ct)
                    ?? throw new NotFoundException("Замовлення", request.Id);
        await OrderAccess.EnsureOwnerAsync(db, user, order.CustomerId, ct);
        return order;
    }
}