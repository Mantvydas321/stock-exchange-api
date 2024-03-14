using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using System.Net;

namespace StockExchange.API.Controllers;

[Route("api/v1/portfolio")]
[ApiController]
public class PortfolioController : ControllerBase
{
    private readonly IMediator _mediator;

    public PortfolioController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> GetPortfolio()
    {
        // TODO implement
        return Ok();
    }

    [HttpPut("deposit")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Deposit(DepositStockCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPut("withdraw")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Withdraw(WithdrawStockCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }
}