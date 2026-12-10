using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Orders;

public record GetCustomerOrdersQuery(int CustomerId, OrderQuery Query) : IRequest<PagedResult<OrderListItemDto>>;

public class GetCustomerOrdersHandler(AppDbContext db)
    : IRequestHandler<GetCustomerOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(GetCustomerOrdersQuery request, CancellationToken ct)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == request.CustomerId, ct))
        {
            throw new NotFoundException("Клієнт", request.CustomerId);
        }

        return await OrderAccess.QueryOrdersAsync(db, request.Query, request.CustomerId, ct);
    }
}