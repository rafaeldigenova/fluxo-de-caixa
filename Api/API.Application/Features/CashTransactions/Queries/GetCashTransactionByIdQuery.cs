
using API.Application.Features.CashTransactions.DTOs;
using API.Domain.Entities;
using API.Domain.Enums;
using MediatR;

namespace API.Application.Features.CashTransactions.Queries
{
    public record GetCashTransactionByIdQuery : IRequest<CashTransactionDTO>
    {
        public Guid Id { get; set; }
    }
}
