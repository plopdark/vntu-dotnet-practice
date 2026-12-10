using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Categories;

public record CreateCategoryCommand(SaveCategoryDto Dto) : IRequest<CategoryDto>;

public class CreateCategoryHandler(AppDbContext db) : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (await db.Categories.AnyAsync(c => c.Name == dto.Name, ct))
        {
            throw new ConflictException($"Категорія «{dto.Name}» уже існує");
        }

        var category = new Category { Name = dto.Name, Description = dto.Description };
        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
        return category.ToDto();
    }
}