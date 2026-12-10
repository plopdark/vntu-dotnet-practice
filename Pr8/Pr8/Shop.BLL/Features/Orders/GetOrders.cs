using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Orders;

public record GetOrdersQuery(OrderQuery Query, bool OnlyMine = false) : IRequest<PagedResult<OrderListItemDto>>;

public class GetOrdersHandler(AppDbContext db, ICurrentUser user)
    : IRequestHandler<GetOrdersQuery, PagedResult<OrderListItemDto>>
{
    public async Task<PagedResult<OrderListItemDto>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var query = request.Query;

        if (request.OnlyMine)
        {
            var myId = await OrderAccess.FindCurrentCustomerIdAsync(db, user, ct);
            return myId is null
                ? new PagedResult<OrderListItemDto>([], query.Page, query.PageSize, 0)
                : await OrderAccess.QueryOrdersAsync(db, query, myId, ct);
        }

        var own = await OrderAccess.GetOwnCustomerIdAsync(db, user, ct);
        return await OrderAccess.QueryOrdersAsync(db, query, own ?? query.CustomerId, ct);
    }
}