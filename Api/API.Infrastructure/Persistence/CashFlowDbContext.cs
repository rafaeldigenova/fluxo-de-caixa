using API.Domain.Common;
using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace API.Infrastructure.Persistence
{
    public class CashFlowDbContext : DbContext
    {
        public DbSet<CashTransaction> CashTransactions { get; set; }
        public DbSet<OutboxMessage> OutboxMessages { get; set; }
        public DbSet<DailyConsolidate> DailyConsolidates { get; set; }

        public CashFlowDbContext(DbContextOptions options) : base(options)
        {
        }
    }
}
