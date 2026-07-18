using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/accounts")]
    public class AccountController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AccountController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> AddAccount([FromBody] AddAccountDto accountDto)
        {
            await _mediator.Send(new AddAccountCommand(accountDto));
            return Ok();
        }
        [HttpGet]
        public async Task<IActionResult> GetAccount([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetAccountQuery(accountDto));
            return Ok(result);
        }
        [HttpGet("company")]
        public async Task<IActionResult> GetCompanyAccounts([FromQuery] string companyName)
        {
            var result = await _mediator.Send(new GetCompanyAccountsQuery(companyName));
            return Ok(result);
        }
        [HttpPost("user-branches")]
        public async Task<IActionResult> GetAllAccountsByUserAndBranches([FromBody] GetAllAccountsByUserAndBranchesDto userAndBranchesDto)
        {
            var result = await _mediator.Send(new GetAccountsByUserAndBranchesQuery(userAndBranchesDto));
            return Ok(result);
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteAccount([FromQuery] GetAccountDto accountDto)
        {
            await _mediator.Send(new DeleteAccountCommand(accountDto));
            return NoContent();
        }
        [HttpPut]
        //---
        public async Task<IActionResult> UpdateAccount([FromBody] UpdateAccountDto accountDto)
        {
            await _mediator.Send(new UpdateAccountCommand(accountDto));
            return NoContent();
        }
        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactionsByAccount([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetEntryLinesByAccountQuery(accountDto));
            return Ok(result);
        }
        //----
        [HttpPost("funds")]
        public async Task<IActionResult> ChangeFunds([FromBody] AddJournalEntryLineDto changeFundsDto)
        {
            await _mediator.Send(new ChangeFundsAccountCommand(changeFundsDto));
            return Ok();
        }
        //_____
        [HttpGet("balance")]
        public async Task<IActionResult> GetAccountBalance([FromQuery] GetAccountDto accountDto)
        {
            var result = await _mediator.Send(new GetAccountBalanceQuery(accountDto));
            return Ok(result);
        }
        //_____
        [HttpPost("balances")]
        public async Task<IActionResult> GetAllBalances([FromBody] List<AccountDto> getAllBalancesDto)
        {
            var result = await _mediator.Send(new GetAllBalancesQuery(getAllBalancesDto));
            return Ok(result);
        }
    }
}