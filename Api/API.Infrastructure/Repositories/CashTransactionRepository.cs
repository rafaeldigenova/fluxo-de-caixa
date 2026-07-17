
using API.Domain.Entities;
using API.Domain.Interfaces.Repositories;
using API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace API.Infrastructure.Repositories
{
    public class CashTransactionRepository : ICashTransactionRepository
    {
        private readonly CashFlowDbContext _context;

        public CashTransactionRepository(CashFlowDbContext context)
        {
            _context = context;
        }

        public async Task AddCashTransaction(CashTransaction cashTransaction, CancellationToken cancellationToken)
        {
            await _context.CashTransactions.AddAsync(cashTransaction, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<CashTransaction?> GetCashTransaction(Guid id, CancellationToken cancellationToken)
        {
            return await _context.CashTransactions.FindAsync(id, cancellationToken);
        }

        public async Task<(int TotalCount, IEnumerable<CashTransaction> Items)> GetPaginatedCashTransactions(int page, int pageSize, CancellationToken cancelationToken)
        {
            var totalCount = await _context.CashTransactions.CountAsync(cancelationToken);
            var items = await _context.CashTransactions
                            .OrderByDescending(ct => ct.CreatedAt)
                            .Skip((page - 1) * pageSize)
                            .Take(pageSize)
                            .ToListAsync(cancelationToken);

            return (totalCount, items);
        }
    }
}
