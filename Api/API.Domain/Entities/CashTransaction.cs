using API.Domain.Enums;

namespace API.Domain.Entities
{
    public class CashTransaction : BaseEntity
    {
        public CashTransactionType Type { get; set; }
        public decimal Value { get; set; }

        public CashTransaction(CashTransactionType type, decimal value)
        {
            Type = type;
            Value = value;
        }
    }
}
