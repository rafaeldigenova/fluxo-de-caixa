
using API.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace API.Infrastructure.Persistence.Configurations
{
    public class CashTransactionConfiguration : IEntityTypeConfiguration<CashTransaction>
    {
        public void Configure(EntityTypeBuilder<CashTransaction> builder)
        {
            builder.ToTable("CashTransactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Value)
                .HasColumnType("decimal(18,2)");

            builder.Property(ct => ct.CreatedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        }
    }
}
