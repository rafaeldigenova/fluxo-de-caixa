using Microsoft.EntityFrameworkCore;
using Outbox.Processor.Persistence.Entities;

namespace Outbox.Processor.Persistence
{
    public class CashFlowDbContext : DbContext
    {
        public DbSet<OutboxMessage> OutboxMessages { get; set; }

        public CashFlowDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
