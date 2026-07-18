using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/user-branch")]
    public class UserBranchController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserBranchController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> AddUserBranch([FromBody] UserBranchDto addUserBranchDto)
        {
            await _mediator.Send(new AddUserBranchCommand(addUserBranchDto));
            return NoContent();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteUserBranch([FromBody] GetUserBranchDto deleteUserBranchDto)
        {
            await _mediator.Send(new DeleteUserBranchCommand(deleteUserBranchDto));
            return NoContent();
        }
        [HttpGet("{userName}")]
        public async Task<IActionResult> GetUserBranch(string userName)
        {
            var userBranch = await _mediator.Send(new GetUserBranchQuery(userName));
            return Ok(userBranch);
        }
        [HttpPut]
        public async Task<IActionResult> UpdateUserBranch([FromBody] UserBranchDto addUserBranchDto)
        {
            await _mediator.Send(new ChangeRoleCommand(addUserBranchDto));
            return NoContent();
        }
        [HttpPost("Role")]
        public async Task<IActionResult> AddRole([FromBody] UserRoleDto userRoleDto)
        {
            await _mediator.Send(new AddRoleCommand(userRoleDto));
            return NoContent();
        }
        [HttpPost("Get-Role")]
        public async Task<IActionResult> GetUserBranch([FromBody] GetUserBranchDto getUserBranchDto)
        {
            var userBranch = await _mediator.Send(new GetUserBranchRoleQuery(getUserBranchDto));
            return Ok(userBranch);
        }
    }
}