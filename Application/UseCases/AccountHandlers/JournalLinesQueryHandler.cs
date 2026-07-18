using Accounting.Application.Dtos;
using Accounting.Application.Services.JournalEntryServices;
using MediatR;

namespace Accounting.Application.UseCases.AccountHandlers
{
    public record GetEntryLinesByAccountQuery(GetAccountDto AccountDto) : IRequest<List<JournalEntryLinesDto>>;
    public class GetEntryLinesByAccountHandler : IRequestHandler<GetEntryLinesByAccountQuery, List<JournalEntryLinesDto>>
    {
        private readonly IJournalEntryQueryService _journalEntryQueryService;
        public GetEntryLinesByAccountHandler(IJournalEntryQueryService journalEntryQueryService)
        {
            _journalEntryQueryService = journalEntryQueryService;
        }
        public async Task<List<JournalEntryLinesDto>> Handle(GetEntryLinesByAccountQuery request, CancellationToken cancellationToken)
        {
            return await _journalEntryQueryService.GetAllJournalEntryLinesByAccount(request.AccountDto, cancellationToken);
        }
    }
}
