using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.DAL.Data;

namespace Shop.BLL.Features.Products;

public record DeleteProductCommand(int Id) : IRequest;

public class DeleteProductHandler(AppDbContext db) : IRequestHandler<DeleteProductCommand>
{
    public async Task Handle(DeleteProductCommand request, CancellationToken ct)
    {
        var product = await db.Products.FindAsync([request.Id], ct)
                      ?? throw new NotFoundException("Товар", request.Id);

        if (await db.OrderItems.AnyAsync(i => i.ProductId == request.Id, ct))
        {
            throw new ConflictException("Не можна видалити товар, який є в замовленнях");
        }

        db.Products.Remove(product);
        await db.SaveChangesAsync(ct);
    }
}