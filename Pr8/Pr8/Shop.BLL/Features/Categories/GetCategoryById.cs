using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Categories;

public record GetCategoryByIdQuery(int Id) : IRequest<CategoryDto>;

public class GetCategoryByIdHandler(AppDbContext db) : IRequestHandler<GetCategoryByIdQuery, CategoryDto>
{
    public async Task<CategoryDto> Handle(GetCategoryByIdQuery request, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([request.Id], ct)
                       ?? throw new NotFoundException("Категорія", request.Id);
        return category.ToDto();
    }
}