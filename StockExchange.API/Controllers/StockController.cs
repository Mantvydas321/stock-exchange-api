using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Constants;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Application.Queries;
using StockExchange.API.Database;
using System.Data;
using System.Net;
using Microsoft.AspNetCore.Authorization;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace StockExchange.API.Controllers;

[Authorize]
[Route("api/v1/stocks")]
[ApiController]
public class StockController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<StockController> _logger;

    public StockController(IMediator mediator, ILogger<StockController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    // TODO: return StockData instead of StockEntity
    [HttpGet]
    [ProducesResponseType(typeof(List<StockEntity>),(int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ListStocks([FromQuery] StocksQuery query)
    {
        var stocks = await _mediator.Send(query);
        return Ok(stocks);
    }
    
    // TODO: return StockData instead of StockEntity
    [HttpGet("{ticker}")]
    [ProducesResponseType(typeof(StockEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetStock(string ticker)
    {
        try
        {
            var order = await _mediator.Send(new StockQuery() { Ticker = ticker });
            return Ok(order);
        }
        catch (StockItemNotFoundException)
        {
            return NotFound();
        }
    }
    
    [HttpGet("{ticker}/orders")]
    [ProducesResponseType(typeof(OrderData), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> GetOrderBook([FromRoute]string ticker, [FromQuery]  OrderBooksQuery query)
    {
        try
        {
            query.Ticker = ticker;
            var orderBooks = await _mediator.Send(query);
            return Ok(orderBooks);
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
    }
}
