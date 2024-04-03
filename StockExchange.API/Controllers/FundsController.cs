using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Constants;
using StockExchange.API.Application.Data;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Application.Queries;
using System.Net;
using Microsoft.AspNetCore.Authorization;

namespace StockExchange.API.Controllers;

[Authorize]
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
    [ProducesResponseType(typeof(FundData), (int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    public async Task<IActionResult> GetFunds()
    {
        try
        {
            var funds = await _mediator.Send(new FundsQuery());
            return Ok(funds);
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
    }

    [HttpPut("deposit")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    public async Task<IActionResult> Deposit(DepositFundsCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (WrongFundDepositAmountException)
        {
            return BadRequest();
        }
    }

    [HttpPut("withdraw")]
    [ProducesResponseType((int)HttpStatusCode.OK)]
    [ProducesResponseType((int)HttpStatusCode.BadRequest)]
    [ProducesResponseType((int)HttpStatusCode.Forbidden)]
    public async Task<IActionResult> Withdraw(WithdrawFundsCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Ok();
        }
        catch (UserUnauthenticatedException)
        {
            return Forbid();
        }
        catch (InsuficientFundsException)
        {
            return BadRequest();
        }
        catch (WrongFundWithdrawAmountException)
        {
            return BadRequest();
        }
    }
}