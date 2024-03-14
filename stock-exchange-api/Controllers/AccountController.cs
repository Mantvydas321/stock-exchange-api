using MediatR;
using Microsoft.AspNetCore.Mvc;
using stock_exchange_api.Application.Commands;
using stock_exchange_api.Application.Data;
using stock_exchange_api.Application.Queries;
using stock_exchange_api.Database;
using System.Data;
using System.Net;

namespace stock_exchange_api.Controllers;

[Route("api/v1/accounts")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly IMediator _mediator;

    public AccountController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("DepositStock")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> DepositStock(DepositStockCommand command)
    {
            await _mediator.Send(command);
            return Created();
    }

    [HttpPost("WithdrawStock")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> WithdrawStock(WithdrawStockCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPost("DepositMoney")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> DepositMoney(DepositMoneyCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPost("WithdrawMoney")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> WithdrawMoney(WithdrawMoneyCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }
}
