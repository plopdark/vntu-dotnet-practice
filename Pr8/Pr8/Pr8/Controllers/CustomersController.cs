using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shop.Api.Auth;
using Shop.BLL.Common;
using Shop.BLL.Dtos;
using Shop.BLL.Features.Customers;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Policy = Policies.StaffOnly)]
public class CustomersController : ControllerBase
{
    private readonly IMediator _mediator;

    public CustomersController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET /api/customers?page={number}
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<PagedResult<CustomerListItemDto>>> GetAll([FromQuery] PageQuery query, CancellationToken ct)
    {
        return await _mediator.Send(new GetCustomersQuery(query), ct);
    }
}