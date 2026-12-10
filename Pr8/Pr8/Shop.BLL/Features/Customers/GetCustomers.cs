using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Customers;

public record GetCustomersQuery(PageQuery Query) : IRequest<PagedResult<CustomerListItemDto>>;

public class GetCustomersHandler(AppDbContext db) : IRequestHandler<GetCustomersQuery, PagedResult<CustomerListItemDto>>
{
    public async Task<PagedResult<CustomerListItemDto>> Handle(GetCustomersQuery request, CancellationToken ct) =>
        await db.Customers
            .OrderBy(c => c.FullName).ThenBy(c => c.Id)
            .Select(c => new CustomerListItemDto(
                c.Id, c.FullName, c.User != null ? c.User.Email : null, c.Phone, c.Orders.Count))
            .ToPagedResultAsync(request.Query, ct);
}