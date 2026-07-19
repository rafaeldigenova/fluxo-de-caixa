using API.Domain.Common;
using API.Domain.Events;
using API.Domain.Interfaces.Repositories;
using MediatR;
using Shared.Messages;
using System.Text.Json;

namespace API.Application.Features.CashTransactions.EventHandlers
{
    public class CashTransactionCreatedEventHandler : INotificationHandler<CashTransactionCreatedDomainEvent>
    {
        private readonly IOutboxRepository _outboxRepository;

        public CashTransactionCreatedEventHandler(IOutboxRepository outboxRepository)
        {
            _outboxRepository = outboxRepository;
        }

        public async Task Handle(CashTransactionCreatedDomainEvent notification, CancellationToken cancellationToken)
        {
            var amount = notification.CashTransaction.Type == Domain.Enums.CashTransactionType.Debit
                ? notification.CashTransaction.Amount * -1
                : notification.CashTransaction.Amount;

            var integrationMessage = new CashTransactionCreatedIntegrationMessage(
                notification.CashTransaction.Id.ToString(),
                amount,
                notification.CashTransaction.Created);

            var outboxMessage = new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Payload = JsonSerializer.Serialize(integrationMessage),
                Type = nameof(CashTransactionCreatedIntegrationMessage),
                CreatedAtUtc = DateTime.UtcNow
            };

            // We're inside the DispatchDomainEventsInterceptor transaction to enforce atomicity, so we don't call commit from the repo.
            await _outboxRepository.AddOutboxMessageNoCommitAsync(outboxMessage, cancellationToken);
        }
    }
}
