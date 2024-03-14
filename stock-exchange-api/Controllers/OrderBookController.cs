using MediatR;
using Microsoft.AspNetCore.Mvc;
using stock_exchange_api.Application.Queries;
using stock_exchange_api.Database;
using System.Net;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace stock_exchange_api.Controllers;

[Route("api/v1/orderBook")]
[ApiController]
public class OrderBookController : ControllerBase
{
    private readonly IMediator _mediator;

    public OrderBookController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{Ticker}")]
    [ProducesResponseType(typeof(OrderFillsEntity), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> GetOrderBook([FromRoute]string Ticker, [FromQuery]  OrderBooksQuery query)
    {
        query.Ticker = Ticker;
        
        var orderBooks = await _mediator.Send(query);
        return Ok(orderBooks);
    }
}
