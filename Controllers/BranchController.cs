using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/branch")]
    public class BranchController : ControllerBase
    {
        private readonly IMediator _mediator;
        public BranchController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBranch([FromBody] BranchDto branchDto)
        {
            await _mediator.Send(new AddBranchCommand(branchDto));
            return NoContent();
        }
        [HttpGet("{branchName}")]
        public async Task<IActionResult> GetBranch(string branchName)
        {
            var branch = await _mediator.Send(new GetBranchQuery(branchName));
            return Ok(branch);
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllBranches()
        {
            var branches = await _mediator.Send(new GetAllBranchesQuery());
            return Ok(branches);
        }
        [HttpGet("company/{companyName}")]
        public async Task<IActionResult> GetAllBranchesByCompany(string companyName)
        {
            var branches = await _mediator.Send(new GetAllBranchesByCompanyQuery(companyName));
            return Ok(branches);
        }
        [Authorize(Roles = "Admin")]
        [HttpDelete("{branchName}")]
        public async Task<IActionResult> DeleteBranch(string branchName)
        {
            await _mediator.Send(new DeleteBranchCommand(branchName));
            return NoContent();
        }
        [Authorize(Roles = "Admin")]
        [HttpPut]
        public async Task<IActionResult> UpdateBranch([FromBody] UpdateBranchDto branchDto)
        {
            await _mediator.Send(new UpdateBranchCommand(branchDto));
            return NoContent();
        }
        [HttpGet("user-branches")]
        public async Task<IActionResult> GetAllByUserBranch([FromQuery] List<UserBranch> userBranches)
        {
            await _mediator.Send(new GetBranchesByUserBranchQuery(userBranches));
            return Ok(userBranches);
        }
    }
}