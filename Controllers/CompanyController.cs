using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("company")]
    public class CompanyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CompanyController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost("CreateCompany")]
        public async Task<IActionResult> CreateCompany([FromBody] AddCompanyDto addCompanyDto)
        {
            await _mediator.Send(new AddCompanyCommand(addCompanyDto));
            return NoContent();
        }

        [HttpGet("GetCompany{companyName}")]
        public async Task<IActionResult> GetCompany(string companyName)
        {
            var company = await _mediator.Send(new GetCompanyQuery(companyName));
            return Ok(company);
        }
        [HttpDelete("DeleteCompany{companyName}")]
        public async Task<IActionResult> DeleteCompany(string companyName)
        {
            await _mediator.Send(new DeleteCompanyCommand(companyName));
            return NoContent();
        }
        [HttpPut("UpdateCompany")]
        public async Task<IActionResult> UpdateCompany([FromBody] AddCompanyDto addCompanyDto)
        {
            await _mediator.Send(new AddCompanyCommand(addCompanyDto));
            return NoContent();
        }
    }
}