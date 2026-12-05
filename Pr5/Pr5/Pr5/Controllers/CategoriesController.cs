using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Dtos;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/categories
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => c.ToDto())
            .ToListAsync(ct);
    }

    // GET /api/categories/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct);
        return category is null ? NotFound() : category.ToDto();
    }

    // GET /api/categories/{id}/products
    [HttpGet("{id:int}/products")]
    public async Task<ActionResult<List<ProductDto>>> GetProducts(int id, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == id, ct))
        {
            return NotFound();
        }

        return await _db.Products
            .Where(p => p.CategoryId == id)
            .OrderBy(p => p.Price)
            .Select(p => p.ToDto())
            .ToListAsync(ct);
    }

    // POST /api/categories
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(SaveCategoryDto dto, CancellationToken ct)
    {
        var category = new Category
        {
            Name = dto.Name,
            Description = dto.Description,
        };
        _db.Categories.Add(category);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category.ToDto());
    }

    // PUT /api/categories/{id}
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, SaveCategoryDto dto, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct);
        if (category is null)
        {
            return NotFound();
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/categories/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct);
        if (category is null)
        {
            return NotFound();
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
