using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Auth;
using Shop.Api.Dtos;
using Shop.Api.Errors;
using Shop.DAL.Data;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/me")]
[Authorize]
public class MeController : ControllerBase
{
    private readonly AppDbContext _db;

    public MeController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/me
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MeDto>> Get(CancellationToken ct)
    {
        var userId = User.GetUserId();

        var user = await _db.Users.Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == userId, ct)
                   ?? throw new NotFoundException("Користувач", userId);
        var customer = await _db.Customers.FirstOrDefaultAsync(c => c.UserId == userId, ct);

        return new MeDto(user.Id, user.Email, user.Role.Name, customer?.Id, customer?.FullName);
    }
}