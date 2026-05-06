using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AutoMapper;
using MediatR;

namespace Accounting.Application.UseCases
{
    public record AddBranchCommand(BranchDto branchDto) : IRequest;

    public class AddBranchHandler : IRequestHandler<AddBranchCommand>
    {
        private readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public AddBranchHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task Handle(AddBranchCommand request, CancellationToken cancellationToken)
        {
            Branch branch = _mapper.Map<Branch>(request.branchDto);
            Company companyId = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.branchDto.companyName).GetOrThrowAsync("the company does not exist");
            branch.company_id = companyId.id;
            branch.company = null;
            await _accountingUnitOfWork.BranchRepository.AddAsync(branch);
        }
    }
    public record GetBranchQuery(string BranchName) : IRequest<BranchDto>;
    public class GetBranchHandler : IRequestHandler<GetBranchQuery, BranchDto>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetBranchHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<BranchDto> Handle(GetBranchQuery request, CancellationToken cancellationToken)
        {
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.BranchName).GetOrThrowAsync("Branch not found");
            var company = await _accountingUnitOfWork.CompanyRepository.GetByIdAsync(branch.company_id).GetOrThrowAsync("Company not found");
            BranchDto branchDto = _mapper.Map<BranchDto>(branch);
            branchDto.companyName = company.name;
            return branchDto;
        }
    }
    public record GetAllBranchesByCompanyQuery(string CompanyName) : IRequest<List<BranchDtoWithoutCompany>>;
    public class GetAllBranchesByCompanyHandler : IRequestHandler<GetAllBranchesByCompanyQuery, List<BranchDtoWithoutCompany>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetAllBranchesByCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<BranchDtoWithoutCompany>> Handle(GetAllBranchesByCompanyQuery request, CancellationToken cancellationToken)
        {
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName).GetOrThrowAsync("Company not found");
            var branches = await _accountingUnitOfWork.BranchRepository.GetAllByCompanyIdAsync(company.id);
            List<BranchDtoWithoutCompany> branchDtos = _mapper.Map<List<BranchDtoWithoutCompany>>(branches);
            return branchDtos;
        }
    }
    public record DeleteBranchCommand(string BranchName) : IRequest;
    public class DeleteBranchHandler : IRequestHandler<DeleteBranchCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        public DeleteBranchHandler(AccountingUnitOfWork accountingUnitOfWork)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
        }
        public async Task Handle(DeleteBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.BranchName).GetOrThrowAsync("Branch not found");
            await _accountingUnitOfWork.BranchRepository.DeleteAsync(branch);
        }
    }

    public record UpdateBranchCommand(UpdateBranchDto branchDto) : IRequest;
    public class UpdateBranchHandler : IRequestHandler<UpdateBranchCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public UpdateBranchHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.branchDto.name).GetOrThrowAsync("Branch not found");
            branch.name = request.branchDto.newName;
            branch.main_branch = request.branchDto.main_branch;
            await _accountingUnitOfWork.BranchRepository.UpdateAsync(branch);
        }
    }
}