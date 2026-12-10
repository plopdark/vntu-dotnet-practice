using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Users;

public record GetUsersQuery(PageQuery Query) : IRequest<PagedResult<UserListItemDto>>;

public class GetUsersHandler(AppDbContext db) : IRequestHandler<GetUsersQuery, PagedResult<UserListItemDto>>
{
    public async Task<PagedResult<UserListItemDto>> Handle(GetUsersQuery request, CancellationToken ct) =>
        await db.Users
            .OrderBy(u => u.Id)
            .Select(u => new UserListItemDto(u.Id, u.Email, u.Role.Name, u.IsActive, u.CreatedAt))
            .ToPagedResultAsync(request.Query, ct);
}