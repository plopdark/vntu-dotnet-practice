using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Me;

public record GetMeQuery : IRequest<MeDto>;

public class GetMeHandler(AppDbContext db, ICurrentUser current) : IRequestHandler<GetMeQuery, MeDto>
{
    public async Task<MeDto> Handle(GetMeQuery request, CancellationToken ct)
    {
        var userId = current.UserId;

        var user = await db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new NotFoundException("Користувач", userId);
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.UserId == userId, ct);

        return new MeDto(user.Id, user.Email, user.Role.Name, customer?.Id, customer?.FullName);
    }
}