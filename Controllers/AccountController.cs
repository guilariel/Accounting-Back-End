using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddAccount")]
        public async Task<IActionResult> AddAccount([FromBody] AddAccountDto accountDto)
        {
            await _mediator.Send(new AddAccountCommand(accountDto));
            return Ok();
        }
        [HttpGet("GetAccount")]
        public async Task<IActionResult> GetAccount([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetAccountQuery(accountDto));
            return Ok(result);
        }
        [HttpGet("GetCompanyAccounts")]
        public async Task<IActionResult> GetCompanyAccounts([FromQuery] string companyName)
        {
            var result = await _mediator.Send(new GetCompanyAccountsQuery(companyName));
            return Ok(result);
        }
        [HttpDelete("DeleteAccount")]
        public async Task<IActionResult> DeleteAccount([FromQuery] GetAccountDto accountDto)
        {
            await _mediator.Send(new DeleteAccountCommand(accountDto));
            return NoContent();
        }
        [HttpPut("UpdateAccount")]
        public async Task<IActionResult> UpdateAccount([FromBody] AddAccountDto accountDto)
        {
            await _mediator.Send(new AddAccountCommand(accountDto));
            return NoContent();
        }
        [HttpGet("GetTransactionsByAccount")]
        public async Task<IActionResult> GetTransactionsByAccount([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetEntryLinesByAccountQuery(accountDto));
            return Ok(result);
        }
        [HttpPost("ChangeFunds")]
        public async Task<IActionResult> ChangeFunds([FromBody] AddJournalEntryLineDto changeFundsDto)
        {
            await _mediator.Send(new ChangeFundsAccountCommand(changeFundsDto));
            return Ok();
        }
        [HttpGet("GetAccountBalance")]
        public async Task<IActionResult> GetAccountBalance([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetAccountBalanceQuery(accountDto));
            return Ok(result);
        }
    }
}