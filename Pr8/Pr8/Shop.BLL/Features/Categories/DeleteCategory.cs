using MediatR;
using Microsoft.EntityFrameworkCore;
using Shop.BLL.Common;
using Shop.DAL.Data;
namespace Shop.BLL.Features.Categories;

public record DeleteCategoryCommand(int Id) : IRequest;

public class DeleteCategoryHandler(AppDbContext db) : IRequestHandler<DeleteCategoryCommand>
{
    public async Task Handle(DeleteCategoryCommand request, CancellationToken ct)
    {
        var category = await db.Categories.FindAsync([request.Id], ct)
                       ?? throw new NotFoundException("Категорія", request.Id);

        if (await db.Products.AnyAsync(p => p.CategoryId == request.Id, ct))
        {
            throw new ConflictException("Не можна видалити категорію, у якій є товари");
        }

        db.Categories.Remove(category);
        await db.SaveChangesAsync(ct);
    }
}