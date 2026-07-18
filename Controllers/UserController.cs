using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task AddUserController([FromBody] AddUserDto addUserDto)
        {
            await _mediator.Send(new AddUserCommand(addUserDto));
        }
        [HttpGet("{email}")]
        public async Task<ActionResult<UserDto>> GetUserByEmailController(string email)
        {
            var user = await _mediator.Send(new GetUserByEmailQuery(email));
            return Ok(user);
        }
        [Authorize]
        [HttpDelete("{email}")]
        public async Task DeleteUserController(string email)
        {
            await _mediator.Send(new DeleteUserCommand(email));
        }
    }
}

/*{
  "userName": "ilias",
  "email": "ilias@gmail.com",
  "password": "123"
}*/