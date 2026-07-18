using Accounting.Application.Dtos;
using Accounting.Application.UseCases;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.Controllers
{
    [ApiController]
    [Route("api/company")]
    public class CompanyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CompanyController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [Authorize]
        [HttpPost("{companyName}")]
        public async Task<IActionResult> CreateCompany(string companyName)
        {
            await _mediator.Send(new AddCompanyCommand(companyName));
            return NoContent();
        }

        [HttpGet("{companyName}")]
        public async Task<IActionResult> GetCompany(string companyName)
        {
            var company = await _mediator.Send(new GetCompanyQuery(companyName));
            return Ok(company);
        }
        [HttpGet("branch-company")]
        public async Task<IActionResult> GetAllCompaniesByBranches([FromQuery] List<BranchDto> Branches)
        {
            var companies = await _mediator.Send(new GetCompaniesByBranchesQuery(Branches));
            return Ok(companies);
        }
        [Authorize]
        [HttpDelete("{companyName}")]
        public async Task<IActionResult> DeleteCompany(string companyName)
        {
            await _mediator.Send(new DeleteCompanyCommand(companyName));
            return NoContent();
        }
        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateCompany([FromBody] UpdateCompanyDto addCompanyDto)
        {
            await _mediator.Send(new UpdateCompanyCommand(addCompanyDto));
            return NoContent();
        }
        [HttpGet("all")]
        public async Task<IActionResult> GetAllCompanies()
        {
            var companies = await _mediator.Send(new GetAllCompaniesQuery());
            return Ok(companies);
        }
    }
}