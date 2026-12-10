using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Products;

public record UpdateProductCommand(int Id, SaveProductDto Dto) : IRequest;

public class UpdateProductHandler(AppDbContext db) : IRequestHandler<UpdateProductCommand>
{
    public async Task Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var dto = request.Dto;
        var product = await db.Products.FindAsync([request.Id], ct)
                      ?? throw new NotFoundException("Товар", request.Id);

        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
        {
            throw new NotFoundException("Категорія", dto.CategoryId);
        }

        if (await db.Products.AnyAsync(p => p.Sku == dto.Sku && p.Id != request.Id, ct))
        {
            throw new ConflictException($"Товар з артикулом {dto.Sku} уже існує");
        }

        product.CategoryId = dto.CategoryId;
        product.Sku = dto.Sku;
        product.Name = dto.Name;
        product.Description = dto.Description;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.IsActive = dto.IsActive;
        await db.SaveChangesAsync(ct);
    }
}