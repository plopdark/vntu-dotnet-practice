using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Auth;
using Shop.Api.Dtos;
using Shop.Api.Errors;
using Shop.Api.Extensions;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/products")]
[Authorize(Policy = Policies.AdminOnly)]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/products?categoryId={id}&search={searchValue}&sortBy={sortType}&desc={type}&page={number}
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<ProductListItemDto>>> GetAll(
        [FromQuery] ProductQuery query, CancellationToken ct)
    {
        IQueryable<Product> products = _db.Products;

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

    // GET /api/products/{id}
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDetailsDto>> GetById(int id, CancellationToken ct)
    {
        var product = await _db.Products
            .Where(p => p.Id == id)
            .Select(p => new ProductDetailsDto(
                p.Id, p.CategoryId, p.Category.Name, p.Sku, p.Name,
                p.Description, p.Price, p.Stock, p.IsActive))
            .FirstOrDefaultAsync(ct);

        return product ?? throw new NotFoundException("Товар", id);
    }

    // POST /api/products
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Create(SaveProductDto dto, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
        {
            throw new NotFoundException("Категорія", dto.CategoryId);
        }

        if (await _db.Products.AnyAsync(p => p.Sku == dto.Sku, ct))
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
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product.ToDto());
    }

    // PUT /api/products/{id}
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveProductDto dto, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Товар", id);

        if (!await _db.Categories.AnyAsync(c => c.Id == dto.CategoryId, ct))
        {
            throw new NotFoundException("Категорія", dto.CategoryId);
        }

        if (await _db.Products.AnyAsync(p => p.Sku == dto.Sku && p.Id != id, ct))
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
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([id], ct)
            ?? throw new NotFoundException("Товар", id);

        if (await _db.OrderItems.AnyAsync(i => i.ProductId == id, ct))
        {
            throw new ConflictException("Не можна видалити товар, який є в замовленнях");
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
