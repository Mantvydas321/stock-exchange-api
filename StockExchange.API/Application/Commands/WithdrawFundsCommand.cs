using MediatR;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace StockExchange.API.Application.Commands;

public class WithdrawFundsCommand : IRequest
{
    [DefaultValue("0.0")]
    [Range(typeof(decimal),"0.01", "1000000000")]
    public decimal Balance { get; set; }
}
