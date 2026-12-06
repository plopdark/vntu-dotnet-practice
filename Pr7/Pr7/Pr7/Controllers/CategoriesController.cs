using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Auth;
using Shop.Api.Dtos;
using Shop.Api.Errors;
using Shop.DAL.Data;
using Shop.DAL.Entities;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/categories")]
[Authorize(Policy = Policies.AdminOnly)]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CategoriesController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/categories
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<CategoryDto>>> GetAll(CancellationToken ct)
    {
        return await _db.Categories
            .OrderBy(c => c.Name)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Description))
            .ToListAsync(ct);
    }

    // GET /api/categories/{id}
    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoryDto>> GetById(int id, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Категорія", id);
        return category.ToDto();
    }

    // GET /api/categories/{id}/products
    [HttpGet("{id:int}/products")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<ProductDto>>> GetProducts(int id, CancellationToken ct)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == id, ct))
        {
            throw new NotFoundException("Категорія", id);
        }

        return await _db.Products
            .Where(p => p.CategoryId == id)
            .OrderBy(p => p.Price)
            .Select(p => new ProductDto(
                p.Id, p.CategoryId, p.Sku, p.Name, p.Description, p.Price, p.Stock, p.IsActive))
            .ToListAsync(ct);
    }

    // POST /api/categories
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoryDto>> Create(SaveCategoryDto dto, CancellationToken ct)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == dto.Name, ct))
        {
            throw new ConflictException($"Категорія «{dto.Name}» уже існує");
        }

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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Update(int id, SaveCategoryDto dto, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Категорія", id);

        if (await _db.Categories.AnyAsync(c => c.Name == dto.Name && c.Id != id, ct))
        {
            throw new ConflictException($"Категорія «{dto.Name}» уже існує");
        }

        category.Name = dto.Name;
        category.Description = dto.Description;
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }

    // DELETE /api/categories/{id}
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var category = await _db.Categories.FindAsync([id], ct)
            ?? throw new NotFoundException("Категорія", id);

        if (await _db.Products.AnyAsync(p => p.CategoryId == id, ct))
        {
            throw new ConflictException("Не можна видалити категорію, у якій є товари");
        }

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}
