using MediatR;
using Microsoft.AspNetCore.Mvc;
using stock_exchange_api.Application.Commands;
using System.Net;

namespace stock_exchange_api.Controllers;

[Route("api/v1/funds")]
[ApiController]
public class FundsController : ControllerBase
{
    private readonly IMediator _mediator;

    public FundsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet()]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> GetFunds()
    {
        // TODO implement
        return Ok();
    }
    
    [HttpPut("deposit")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Deposit(DepositMoneyCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }

    [HttpPut("withdraw")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Withdraw(WithdrawMoneyCommand command)
    {
        await _mediator.Send(command);
        return Created();
    }
}
