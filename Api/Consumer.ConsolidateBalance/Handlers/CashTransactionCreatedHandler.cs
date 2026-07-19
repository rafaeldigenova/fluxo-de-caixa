using Consumer.ConsolidateBalance.Persistence;
using Consumer.ConsolidateBalance.Persistence.Repositories;
using Shared.Messages;

namespace CustomerService.Handlers;

public class CashTransactionCreatedIntegrationMessageHandler(DailyConsolidateRepository repository)
{
    public async Task HandleAsync(CashTransactionCreatedIntegrationMessage message, CancellationToken cancellationToken)
    {
        Console.WriteLine($"Processing transaction {message.id}, amount: {message.amount}");

        await repository.UpdateDailyConsolidateAsync(message.createdAt, message.amount);
        
    }
}