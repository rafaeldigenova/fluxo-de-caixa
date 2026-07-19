namespace Shared.Messages
{
    public record CashTransactionCreatedIntegrationMessage (string id, decimal amount, DateTimeOffset createdAt);
}
