
using API.Domain.Common;
using API.Domain.Entities;
using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace API.Infrastructure.Repositories
{
    public class OutboxRepository : IOutboxRepository
    {
        private readonly CashFlowDbContext _context;

        public OutboxRepository(CashFlowDbContext context)
        {
            _context = context;
        }

        public async Task AddOutboxMessageNoCommitAsync(OutboxMessage outboxMessage, CancellationToken ct)
        {
            await _context.OutboxMessages.AddAsync(outboxMessage, ct);
        }
    }
}
