using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Users;

public record ChangeUserRoleCommand(int Id, ChangeRoleDto Dto) : IRequest;

public class ChangeUserRoleHandler(AppDbContext db, ICurrentUser current) : IRequestHandler<ChangeUserRoleCommand>
{
    public async Task Handle(ChangeUserRoleCommand request, CancellationToken ct)
    {
        var user = await db.Users.FindAsync([request.Id], ct)
                   ?? throw new NotFoundException("Користувач", request.Id);

        if (request.Id == current.UserId && request.Dto.Role != RoleNames.Admin)
        {
            throw new ConflictException("Не можна зняти роль Admin із себе");
        }

        var role = await db.Roles.FirstAsync(r => r.Name == request.Dto.Role, ct);
        user.RoleId = role.Id;
        await db.SaveChangesAsync(ct);
    }
}