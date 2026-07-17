
using API.Domain.Enums;
using MediatR;

namespace API.Application.Features.CashTransactions.Commands
{
    public record CreateCashTransactionCommand : IRequest<Guid>
    {
        public CashTransactionType Type { get; set; }
        public decimal Value { get; set; }
    }
}
