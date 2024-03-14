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
public class OrdersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IMediator mediator, ILogger<OrdersController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    [HttpPost("CreateSellOrder")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateSellOrder([FromBody] CreateSellOrderCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPost("CreateBuyOrder")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> CreateBuyOrder([FromBody] CreateBuyOrderCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPut("{orderId}/CancelOrder")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> CancelOrder(Guid orderId)
    {
        CancelOrderCommand command = new CancelOrderCommand() { Id = orderId};
        await _mediator.Send(command);
        return Ok();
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

    [HttpGet("ListOrders")]
    [ProducesResponseType(typeof(List<ActiveOrderEntity>), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ListOrders([FromQuery] OrdersQuery query)
    {
        var orders = await _mediator.Send(query);
        return Ok(orders);
    }
}
