
using API.Application.Common.Models;
using API.Application.Features.CashTransactions.DTOs;
using API.Domain.Entities;
using API.Domain.Enums;
using MediatR;

namespace API.Application.Features.CashTransactions.Queries
{
    public record GetCashTransactionsPageQuery : IRequest<PaginatedList<CashTransactionDTO>>
    {
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
