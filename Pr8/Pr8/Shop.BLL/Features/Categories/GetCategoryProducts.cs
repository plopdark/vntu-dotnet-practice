using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Categories;

public record GetCategoryProductsQuery(int Id) : IRequest<List<ProductDto>>;

public class GetCategoryProductsHandler(AppDbContext db) : IRequestHandler<GetCategoryProductsQuery, List<ProductDto>>
{
    public async Task<List<ProductDto>> Handle(GetCategoryProductsQuery request, CancellationToken ct)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == request.Id, ct))
        {
            throw new NotFoundException("Категорія", request.Id);
        }

        return await db.Products
            .Where(p => p.CategoryId == request.Id)
            .OrderBy(p => p.Price)
            .Select(p => new ProductDto(
                p.Id, p.CategoryId, p.Sku, p.Name, p.Description, p.Price, p.Stock, p.IsActive))
            .ToListAsync(ct);
    }
}