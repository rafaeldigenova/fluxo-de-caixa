using API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Application.Features.CashTransactions.DTOs
{
    public class CashTransactionDTO
    {
        public string Id { get; set; }
        public string Type { get; set; }
        public string CreatedAt { get; set; }
        public decimal Amount { get; set; }

        public CashTransactionDTO(CashTransaction cashTransaction)
        {
            Id = cashTransaction.Id.ToString();
            Type = cashTransaction.Type.ToString();
            CreatedAt = cashTransaction.Created.ToString();
            Amount = cashTransaction.Amount;
        }
    }
}
