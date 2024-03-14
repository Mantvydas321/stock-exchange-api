using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Constants;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Queries;
using StockExchange.API.Database;
using System.Data;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace StockExchange.API.Controllers;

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

    [HttpGet]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> ListStocks()
    {
        // TODO: list stocks 
        return Ok();
    }
    
    [HttpGet("{ticker}")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    public async Task<IActionResult> GetStock(string ticker)
    {
        // TODO: list stocks 
        return Ok();
    }
    
    [HttpGet("{ticker}/orders")]
    [ProducesResponseType(typeof(OrderFillsEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> GetOrderBook([FromRoute]string ticker, [FromQuery]  OrderBooksQuery query)
    {
        query.Ticker = ticker;
        var orderBooks = await _mediator.Send(query);
        return Ok(orderBooks);
    }
}
