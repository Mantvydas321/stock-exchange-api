using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Constants;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Application.Queries;
using StockExchange.API.Database;
using System.Net;
using Microsoft.AspNetCore.Authorization;

namespace StockExchange.API.Controllers;

[Authorize]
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
        try
        {
            var orders = await _mediator.Send(query);
            return Ok(orders);
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
    }

    [HttpGet("{orderId:guid}")]
    [ProducesResponseType(typeof(ActiveOrderEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetOrder(Guid orderId)
    {
        try
        {
            var username = HttpContext.User.Claims.FirstOrDefault(c => c.Type == CustomClaimType.Name);
            _logger.LogInformation("username {}", username);

            var order = await _mediator.Send(new OrderQuery() { OrderId = orderId });
            return Ok(order);
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (OrderIsNotYoursException) 
        {
            return Forbid();
        }

    }

    [HttpPost]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Created();
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
    }

    [HttpPut("{orderId}")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Update(Guid orderId, UpdateOrderCommand command)
    {
        command.OrderId = orderId;
        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (OrderNotFoundException)
        {
            return NotFound();
        }
        catch (OrderIsNotYoursException)
        {
            return Forbid();
        }
    }

    [HttpPut("{orderId}/cancel")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Cancel(Guid orderId)
    {
        try
        {
            CancelOrderCommand command = new CancelOrderCommand() { Id = orderId };
            await _mediator.Send(command);
            return Ok();
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (OrderNotFoundException)
        {
            return NotFound();
        }
        catch (OrderIsFilledException)
        {
            return Forbid();
        }
        catch (OrderIsPartiallyFilledException)
        {
            return Forbid();
        }
        catch (OrderIsNotYoursException)
        {
            return Forbid();
        }

    }

}
