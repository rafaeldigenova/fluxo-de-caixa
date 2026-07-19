using API.Domain.Entities;
using API.Domain.Interfaces.Repositories;
using MediatR;

namespace API.Application.Features.CashTransactions.Commands
{
    public class CreateCashTransactionHandler : IRequestHandler<CreateCashTransactionCommand, Guid>
    {
        private readonly ICashTransactionRepository _repository;

        public CreateCashTransactionHandler(ICashTransactionRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CreateCashTransactionCommand request, CancellationToken cancellationToken)
        {
            var cashTransaction = CashTransaction.Create(request.Type, request.Value);
            await _repository.AddCashTransaction(cashTransaction, cancellationToken);
            return cashTransaction.Id;
        }
    }
}
