using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("Branch")]
    public class BranchController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BranchController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("CreateBranch")]
        public async Task<IActionResult> CreateBranch([FromBody] BranchDto branchDto)
        {
            await _mediator.Send(new AddBranchCommand(branchDto));
            return NoContent();
        }
        [HttpGet("GetBranch{branchName}")]
        public async Task<IActionResult> GetBranch(string branchName)
        {
            var branch = await _mediator.Send(new GetBranchQuery(branchName));
            return Ok(branch);
        }
        [HttpGet("GetAllBranchesByCompany{companyName}")]
        public async Task<IActionResult> GetAllBranchesByCompany(string companyName)
        {
            var branches = await _mediator.Send(new GetAllBranchesByCompanyQuery(companyName));
            return Ok(branches);
        }
        [HttpDelete("DeleteBranch{branchName}")]
        public async Task<IActionResult> DeleteBranch(string branchName)
        {
            await _mediator.Send(new DeleteBranchCommand(branchName));
            return NoContent();
        }
        [HttpPut("UpdateBranch")]
        public async Task<IActionResult> UpdateBranch([FromBody] UpdateBranchDto branchDto)
        {
            await _mediator.Send(new UpdateBranchCommand(branchDto));
            return NoContent();
        }
    }
}