using Consumer.ConsolidateBalance.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Consumer.ConsolidateBalance.Persistence
{
    public class CashFlowReportingDbContext : DbContext
    {
        public DbSet<DailyConsolidate> DailyConsolidates { get; set; }
        public CashFlowReportingDbContext(DbContextOptions<CashFlowReportingDbContext> options) : base(options)
        {
        }
    }
}
