using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Products;

public record CreateProductCommand(SaveProductDto Dto) : IRequest<ProductDto>;

public class CreateProductHandler(AppDbContext db) : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
        {
            throw new NotFoundException("Категорія", dto.CategoryId);
        }

        if (await db.Products.AnyAsync(p => p.Sku == dto.Sku, ct))
        {
            throw new ConflictException($"Товар з артикулом {dto.Sku} уже існує");
        }

        var product = new Product
        {
            CategoryId = dto.CategoryId,
            Sku = dto.Sku,
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock,
            IsActive = dto.IsActive,
        };
        db.Products.Add(product);
        await db.SaveChangesAsync(ct);
        return product.ToDto();
    }
}