namespace API.Presentation.Features.CashTransactions
{
    public class CreateCashTransactionRequest
    {
        public string Type { get; set; } = "";
        public decimal Value { get; set; }
    }
}
