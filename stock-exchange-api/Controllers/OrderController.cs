using MediatR;
using Microsoft.AspNetCore.Mvc;
using stock_exchange_api.Application.Commands;
using stock_exchange_api.Application.Constants;
using stock_exchange_api.Application.Data;
using stock_exchange_api.Application.Queries;
using stock_exchange_api.Database;
using System.Data;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace stock_exchange_api.Controllers;

[Route("api/v1/orders")]
[ApiController]
public class OrderController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrderController> _logger;

    public OrderController(IMediator mediator, ILogger<OrderController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ActiveOrderEntity>), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> List([FromQuery] OrdersQuery query)
    {
        var orders = await _mediator.Send(query);
        return Ok(orders);
    }
    
    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(ActiveOrderEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetOrder(Guid orderId)
    {
        var username = HttpContext.User.Claims.FirstOrDefault(c => c.Type == CustomClaimType.Name);
        _logger.LogInformation("username {}", username);

        var order = await _mediator.Send(new OrderQuery() { OrderId = orderId });
        return Ok(order);
    }

    [HttpPost]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }
    
    [HttpPut("{orderId}")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Update(Guid orderId)
    {
        // TODO: Implement the logic
        return Ok();
    }
    
    [HttpPut("{orderId}/cancel")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Cancel(Guid orderId)
    {
        CancelOrderCommand command = new CancelOrderCommand() { Id = orderId};
        await _mediator.Send(command);
        return Ok();
    }
    
}
