using API.Application.Features.CashTransactions.DTOs;
using API.Domain.Entities;
using API.Domain.Interfaces.Repositories;
using MediatR;

namespace API.Application.Features.CashTransactions.Queries
{
    public class GetCashTransactionByIdHandler : IRequestHandler<GetCashTransactionByIdQuery, CashTransactionDTO?>
    {
        private readonly ICashTransactionRepository _repository;

        public GetCashTransactionByIdHandler(ICashTransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<CashTransactionDTO?> Handle(GetCashTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var cashTransaction = await _repository.GetCashTransaction(request.Id, cancellationToken);

            if (cashTransaction == null) return null;

            return new CashTransactionDTO(cashTransaction);
        }
    }
}
