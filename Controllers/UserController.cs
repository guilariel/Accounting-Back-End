using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("Users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("AddUser")]
        public async Task AddUserController([FromBody] AddUserDto addUserDto)
        {
            await _mediator.Send(new AddUserCommand(addUserDto));
        }
        [HttpGet("GetUserByEmail")]
        public async Task<ActionResult<UserDto>> GetUserByEmailController(string email)
        {
            var user = await _mediator.Send(new GetUserByEmailQuery(email));
            return Ok(user);
        }

        [HttpDelete("DeleteUser/{Email}")]
        public async Task DeleteUserController(string Email)
        {
            await _mediator.Send(new DeleteUserCommand(Email));
        }
    }
}

/*{
  "userName": "ilias",
  "email": "ilias@gmail.com",
  "password": "123"
}*/