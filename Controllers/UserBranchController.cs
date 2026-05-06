using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("userbranch")]
    public class UserBranchController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserBranchController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddUserBranch")]
        public async Task<IActionResult> AddUserBranch([FromBody] UserBranchDto addUserBranchDto)
        {
            await _mediator.Send(new AddUserBranchCommand(addUserBranchDto));
            return NoContent();
        }
        [HttpDelete("DeleteUserBranch")]
        public async Task<IActionResult> DeleteUserBranch([FromBody] GetUserBranchDto deleteUserBranchDto)
        {
            await _mediator.Send(new DeleteUserBranchCommand(deleteUserBranchDto));
            return NoContent();
        }
        [HttpGet("GetUserBranch{UserName}")]
        public async Task<IActionResult> GetUserBranch(string UserName)
        {
            var userBranch = await _mediator.Send(new GetUserBranchQuery(UserName));
            return Ok(userBranch);
        }
        [HttpPut("UpdateUserBranch")]
        public async Task<IActionResult> UpdateUserBranch([FromBody] UserBranchDto addUserBranchDto)
        {
            await _mediator.Send(new ChangeRoleCommand(addUserBranchDto));
            return NoContent();
        }
        [HttpPost("AddRole")]
        public async Task<IActionResult> AddRole([FromBody] UserRoleDto userRoleDto)
        {
            await _mediator.Send(new AddRoleCommand(userRoleDto));
            return NoContent();
        }
    }
}