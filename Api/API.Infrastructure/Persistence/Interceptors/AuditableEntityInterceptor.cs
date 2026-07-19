using API.Domain.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace API.Infrastructure.Persistence.Interceptors
{
    public class AuditableEntityInterceptor : SaveChangesInterceptor
    {
        //TODO: update with Authenticated user
        private readonly string _currentUserService = "rafael.digenova";

        private readonly TimeProvider _timeProvider;

        public AuditableEntityInterceptor(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }

        public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
        {
            UpdateAuditableEntities(eventData.Context);
            return base.SavingChanges(eventData, result);
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            UpdateAuditableEntities(eventData.Context);
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        private void UpdateAuditableEntities(DbContext? context)
        {
            if (context == null) return;

            var entries = context.ChangeTracker.Entries<BaseAuditableEntity>();

            foreach (var entry in entries)
            {
                if (entry.State is EntityState.Added or EntityState.Modified || HasChangedOwnedEntities(entry))
                {
                    var utcNow = _timeProvider.GetUtcNow();

                    if (entry.State == EntityState.Added)
                    {
                        entry.Entity.CreatedBy = _currentUserService;
                        entry.Entity.Created = utcNow;
                    }
                    else if (entry.State == EntityState.Modified)
                    {
                        entry.Entity.LastModifiedBy = _currentUserService;
                        entry.Entity.LastModified = utcNow;
                    }
                }
            }
        }

        public bool HasChangedOwnedEntities(EntityEntry entry) =>
            entry.References.Any(r =>
                r.TargetEntry != null &&
                r.TargetEntry.Metadata.IsOwned() &&
                r.TargetEntry.State is EntityState.Added or EntityState.Modified);
    }
}
