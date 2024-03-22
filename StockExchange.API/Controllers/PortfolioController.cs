using MediatR;
using Microsoft.AspNetCore.Mvc;
using StockExchange.API.Application.Commands;
using StockExchange.API.Application.Exceptions;
using StockExchange.API.Application.Queries;
using System.Net;
using Microsoft.AspNetCore.Authorization;

namespace StockExchange.API.Controllers;

[Authorize]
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
        try
        {
            var portfolio = await _mediator.Send(new PortfolioQuery());
            return Ok(portfolio);
        }
        catch(UserUnauthenticatedException)
        {
            return Forbid();
        }

    }

    [HttpPut("deposit")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Deposit(DepositPortfolioCommand command)
    {
        try
        {
            await _mediator.Send(command);
            return Created();
        }
        catch(UserUnauthenticatedException)
        {
            return Forbid();
        }
		catch (WrongPortfolioDepositAmountException)
		{
			return BadRequest();
		}

	}

    [HttpPut("withdraw")]
    [ProducesResponseType((int)HttpStatusCode.Created)]
    [ProducesResponseType((int)HttpStatusCode.NoContent)]
    public async Task<IActionResult> Withdraw(WithdrawPortfolioCommand command)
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
        catch (StockItemNotFoundException)
        {
            return NotFound();
        }
        catch (InsufficientStockQuantityException)
        {
            return BadRequest();
        }
		catch (WrongPortfolioWithdrawAmountException)
		{
			return BadRequest();
		}
	}
}