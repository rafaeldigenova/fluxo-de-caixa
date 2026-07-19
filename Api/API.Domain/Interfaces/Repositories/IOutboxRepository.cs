using API.Domain.Common;
using API.Domain.Entities;

namespace API.Domain.Interfaces.Repositories
{
    public interface IOutboxRepository
    {
        Task AddOutboxMessageNoCommitAsync(OutboxMessage outboxMessage, CancellationToken cancellationToken);
    }
}
