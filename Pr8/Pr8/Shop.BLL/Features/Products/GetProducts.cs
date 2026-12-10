using MediatR;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.BLL.Features.Products;

public record GetProductsQuery(ProductQuery Query) : IRequest<PagedResult<ProductListItemDto>>;

public class GetProductsHandler(AppDbContext db) : IRequestHandler<GetProductsQuery, PagedResult<ProductListItemDto>>
{
    public async Task<PagedResult<ProductListItemDto>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var query = request.Query;
        IQueryable<Product> products = db.Products;

        if (query.CategoryId is not null)
        {
            products = products.Where(p => p.CategoryId == query.CategoryId);
        }

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim().ToLower();
            products = products.Where(p => p.Name.ToLower().Contains(search));
        }

        products = (query.SortBy, query.Desc) switch
        {
            ("price", false) => products.OrderBy(p => p.Price).ThenBy(p => p.Id),
            ("price", true) => products.OrderByDescending(p => p.Price).ThenBy(p => p.Id),
            (_, true) => products.OrderByDescending(p => p.Name).ThenBy(p => p.Id),
            _ => products.OrderBy(p => p.Name).ThenBy(p => p.Id),
        };

        return await products
            .Select(p => new ProductListItemDto(p.Id, p.Category.Name, p.Sku, p.Name, p.Price, p.Stock))
            .ToPagedResultAsync(query, ct);
    }
}