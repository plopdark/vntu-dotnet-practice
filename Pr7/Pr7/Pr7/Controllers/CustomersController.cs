using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Auth;
using Shop.Api.Dtos;
using Shop.Api.Extensions;
using Shop.DAL.Data;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Policy = Policies.StaffOnly)]
public class CustomersController : ControllerBase
{
    private readonly AppDbContext _db;

    public CustomersController(AppDbContext db)
    {
        _db = db;
    }

    // GET /api/customers?page={number}
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<CustomerListItemDto>>> GetAll([FromQuery] PageQuery query, CancellationToken ct)
    {
        return await _db.Customers
            .OrderBy(c => c.FullName).ThenBy(c => c.Id)
            .Select(c => new CustomerListItemDto(
                c.Id, c.FullName, c.User != null ? c.User.Email : null, c.Phone, c.Orders.Count))
            .ToPagedResultAsync(query, ct);
    }
}