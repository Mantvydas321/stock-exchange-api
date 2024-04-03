using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Constants;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Application.Queries;
using StockExchange.API.Database;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using StockExchange.API.Application.Data;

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
    [ProducesResponseType(typeof(List<OrderData>), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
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
    [ProducesResponseType(typeof(OrderData), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    public async Task<IActionResult> GetOrder(Guid orderId)
    {
        try
        {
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
        catch (OrderNotFoundException)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateOrderCommand command)
    {
        try
        {
            var id = await _mediator.Send(command);
            return Created("/api/v1/orders/" + id, null);
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (OrderVolumeTooLowException)
        {
            return BadRequest();
        }
        catch (OrderPriceTooLowException)
        {
            return BadRequest();
        }
        catch (UnderAMinuteException)
        {
            return BadRequest();
        }
        catch (OverAMonthException)
        {
            return BadRequest();
        }
        catch (NotEnoughBalanceException)
        {
            return BadRequest();
        }
        catch (InsuficientStockException)
        {
            return BadRequest();
        }
    }

    [HttpPut("{orderId}")]
    [ProducesResponseType(typeof(string), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    [ProducesResponseType((int)HttpStatusCode.NotFound)]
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
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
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
        catch (InvalidOrderStatusException)
        {
            return BadRequest();
        }
        catch (OrderIsNotYoursException)
        {
            return Forbid();
        }
    }
}