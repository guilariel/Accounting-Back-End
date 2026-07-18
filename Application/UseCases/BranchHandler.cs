using Accounting.Application.Dtos;
using Accounting.Application.Extensions;
using Accounting.Infraestructure.EF;
using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Identity;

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
            Company companyId = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.branchDto.companyName, cancellationToken   ).GetOrThrowAsync("the company does not exist");
            branch.company_id = companyId.id;
            await _accountingUnitOfWork.BranchRepository.AddAsync(branch, cancellationToken);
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
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.BranchName, cancellationToken).GetOrThrowAsync("Branch not found");
            var company = await _accountingUnitOfWork.CompanyRepository.GetByIdAsync(new object[] { branch.company_id }, cancellationToken).GetOrThrowAsync("Company not found");
            BranchDto branchDto = _mapper.Map<BranchDto>(branch);
            branchDto.companyName = company.name;
            return branchDto;
        }
    }
    public record GetAllBranchesByCompanyQuery(string CompanyName) : IRequest<List<BranchDto>>;
    public class GetAllBranchesByCompanyHandler : IRequestHandler<GetAllBranchesByCompanyQuery, List<BranchDto>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetAllBranchesByCompanyHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<BranchDto>> Handle(GetAllBranchesByCompanyQuery request, CancellationToken cancellationToken)
        {
            var company = await _accountingUnitOfWork.CompanyRepository.GetByNameAsync(request.CompanyName, cancellationToken).GetOrThrowAsync("Company not found");
            var branches = await _accountingUnitOfWork.BranchRepository.GetAllByCompanyIdAsync(company.id, cancellationToken);
            List<BranchDto> branchDtos = _mapper.Map<List<BranchDto>>(branches);
            foreach (var branchDto in branchDtos)
            {
                branchDto.companyName = company.name;
            }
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
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.BranchName, cancellationToken).GetOrThrowAsync("Branch not found");

            await _accountingUnitOfWork.BranchRepository.DeleteAsync(branch, cancellationToken);
        }
    }

    public record UpdateBranchCommand(UpdateBranchDto branchDto) : IRequest;
    public class UpdateBranchHandler : IRequestHandler<UpdateBranchCommand>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IMapper _mapper;
        public UpdateBranchHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper, UserManager<IdentityUser> userManager)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task Handle(UpdateBranchCommand request, CancellationToken cancellationToken)
        {
            var branch = await _accountingUnitOfWork.BranchRepository.GetByNameAsync(request.branchDto.name, cancellationToken).GetOrThrowAsync("Branch not found");
            branch.name = request.branchDto.newName;
            branch.main_branch = request.branchDto.main_branch;
            var user = await _userManager.FindByNameAsync(request.branchDto.user_name);
            var userBranch = await _accountingUnitOfWork.UserBranchRepository.GetByIdAsync(new object[] { user.Id, branch.id}, cancellationToken);

            await _accountingUnitOfWork.BranchRepository.UpdateAsync(branch, cancellationToken);
        }
    }
    public record GetBranchesByUserBranchQuery(List<UserBranch> UserBranches) : IRequest<List<BranchDtoWithoutCompany>>;

    public class GetBranchesByUserBranchHandler : IRequestHandler<GetBranchesByUserBranchQuery, List<BranchDtoWithoutCompany>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetBranchesByUserBranchHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<BranchDtoWithoutCompany>> Handle(GetBranchesByUserBranchQuery request, CancellationToken cancellationToken)
        {
            List<int> branchIds = request.UserBranches.Select(ub => ub.branch_id).ToList();
            List<Branch> branches = await _accountingUnitOfWork.BranchRepository.GetAllByIds(branchIds, cancellationToken);
            List<BranchDtoWithoutCompany> branchDtos = _mapper.Map<List<BranchDtoWithoutCompany>>(branches);
            return branchDtos;
        }
    }
    public record GetAllBranchesQuery() : IRequest<List<BranchDto>>;

    public class GetAllBranhcesHandler : IRequestHandler<GetAllBranchesQuery, List<BranchDto>>
    {
        public readonly AccountingUnitOfWork _accountingUnitOfWork;
        private readonly IMapper _mapper;
        public GetAllBranhcesHandler(AccountingUnitOfWork accountingUnitOfWork, IMapper mapper)
        {
            _accountingUnitOfWork = accountingUnitOfWork;
            _mapper = mapper;
        }
        public async Task<List<BranchDto>> Handle(GetAllBranchesQuery request, CancellationToken cancellationToken)
        {
            IEnumerable<Branch> branches = await _accountingUnitOfWork.BranchRepository.GetAllAsync(cancellationToken);
            List<BranchDto> BranchesDto = _mapper.Map<List<BranchDto>>(branches);
            return BranchesDto;
        }
    }
}