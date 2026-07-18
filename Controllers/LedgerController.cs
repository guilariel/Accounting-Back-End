using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/ledger")]
    public class LedgerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public LedgerController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("Latest")]
        public async Task<IActionResult> GetLatestLedger([FromQuery] GetLedgerDto ledgerDto)
        {
            var result = await _mediator.Send(new GetLedgerQuery(ledgerDto));
            return Ok(result);
        }
        [HttpGet("by-time")]
        public async Task<IActionResult> GetLedgerByTime([FromQuery] GetLedgerByTime getLedgerByTime)
        {
            var result = await _mediator.Send(new GetLedgerByDateQuery(getLedgerByTime));
            return Ok(result);
        }
    }
}
