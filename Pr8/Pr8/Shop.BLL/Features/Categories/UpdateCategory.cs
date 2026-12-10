using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Categories;

public record UpdateCategoryCommand(int Id, SaveCategoryDto Dto) : IRequest;

public class UpdateCategoryHandler(AppDbContext db) : IRequestHandler<UpdateCategoryCommand>
{
    public async Task Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var category = await db.Categories.FindAsync([request.Id], ct)
                       ?? throw new NotFoundException("Категорія", request.Id);

        if (await db.Categories.AnyAsync(c => c.Name == dto.Name && c.Id != request.Id, ct))
        {
            throw new ConflictException($"Категорія «{dto.Name}» уже існує");
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        await db.SaveChangesAsync(ct);
    }
}