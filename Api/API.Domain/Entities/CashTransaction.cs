using API.Domain.Common;
using API.Domain.Enums;
using API.Domain.Events;

namespace API.Domain.Entities
{
    public class CashTransaction : BaseAuditableEntity
    {
        public CashTransactionType Type { get; set; }
        public decimal Amount { get; set; }

        public static CashTransaction Create(CashTransactionType type, decimal amount)
        {
            var cashTransaction = new CashTransaction { Type = type, Amount = amount, Created = DateTimeOffset.UtcNow};
            cashTransaction.AddDomainEvent(new CashTransactionCreatedDomainEvent(cashTransaction));
            return cashTransaction;
        }
    }
}
