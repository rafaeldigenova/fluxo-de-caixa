using API.Application.Common.Models;
using API.Application.Features.CashTransactions.DTOs;
using API.Domain.Entities;
using API.Domain.Interfaces.Repositories;
using MediatR;

namespace API.Application.Features.CashTransactions.Queries
{
    public class GetCashTransactionsPageHandler : IRequestHandler<GetCashTransactionsPageQuery, PaginatedList<CashTransactionDTO>>
    {
        private readonly ICashTransactionRepository _repository;

        public GetCashTransactionsPageHandler(ICashTransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<PaginatedList<CashTransactionDTO>> Handle(GetCashTransactionsPageQuery request, CancellationToken cancellationToken)
        {
            var paginatedResult = await _repository.GetPaginatedCashTransactions(request.Page, request.PageSize, cancellationToken);
            return new PaginatedList<CashTransactionDTO>(request.Page, request.PageSize, paginatedResult.TotalCount, paginatedResult.Items.Select(t => new CashTransactionDTO(t)));
        }
    }
}
