using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Products;

public record GetProductByIdQuery(int Id) : IRequest<ProductDetailsDto>;

public class GetProductByIdHandler(AppDbContext db) : IRequestHandler<GetProductByIdQuery, ProductDetailsDto>
{
    public async Task<ProductDetailsDto> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var product = await db.Products
            .Where(p => p.Id == request.Id)
            .Select(p => new ProductDetailsDto(
                p.Id, p.CategoryId, p.Category.Name, p.Sku, p.Name,
                p.Description, p.Price, p.Stock, p.IsActive))
            .FirstOrDefaultAsync(ct);

        return product ?? throw new NotFoundException("Товар", request.Id);
    }
}