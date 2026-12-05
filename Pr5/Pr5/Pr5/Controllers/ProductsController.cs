using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/products
    [HttpGet]
    public async Task<ActionResult<List<ProductDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Products
            .OrderBy(p => p.Name)
            .Select(p => p.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/products/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([id], ct);
        return product is null ? NotFound() : product.ToDto();
    }

    // POST /api/products
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(SaveProductDto dto, CancellationToken ct)
    {
        if (await _db.Products.AnyAsync(p => p.Sku == dto.Sku, ct))
        {
            return Conflict($"Товар з артикулом {dto.Sku} уже існує");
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
    public async Task<IActionResult> Update(int id, SaveProductDto dto, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([id], ct);
        if (product is null)
        {
            return NotFound();
        }

        if (await _db.Products.AnyAsync(p => p.Sku == dto.Sku && p.Id != id, ct))
        {
            return Conflict($"Товар з артикулом {dto.Sku} уже існує");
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
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var product = await _db.Products.FindAsync([id], ct);
        if (product is null)
        {
            return NotFound();
        }

        _db.Products.Remove(product);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
