using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BalanceController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BalanceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("Get Latest Balance Branch")]
        public async Task<GeneralBalanceDto> GetGeneralBalance([FromQuery] GetGeneralBalanceBranchDto BalanceDto)
        {
            return await _mediator.Send(new GetGeneralBalaneBranchQuery(BalanceDto));
        }
        [HttpGet("Get Latest Balance Company")]
        public async Task<GeneralBalanceDto> GetGeneralBalanceCompany([FromQuery] GetGeneralBalanceCompanyDto BalanceDto)
        {
            return await _mediator.Send(new GetGeneralBalanceCompanyQuery(BalanceDto));
        }
    }
}
