using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/balance")]
    public class BalanceController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BalanceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("branch")]
        public async Task<GeneralBalanceDto> GetGeneralBalance([FromQuery] GetGeneralBalanceBranchDto BalanceDto)
        {
            return await _mediator.Send(new GetGeneralBalaneBranchQuery(BalanceDto));
        }
        [HttpGet("company")]
        public async Task<GeneralBalanceDto> GetGeneralBalanceCompany([FromQuery] GetGeneralBalanceCompanyDto BalanceDto)
        {
            return await _mediator.Send(new GetGeneralBalanceCompanyQuery(BalanceDto));
        }
        [HttpPost("AllBranches")]
        public async Task<List<GeneralBalanceDto>> GetGeneralBalanceAllBranches([FromBody] List<BranchDto> branches)
        {
            return await _mediator.Send(new GetBalancesByBranchesQuery(branches));
        }
    }
}