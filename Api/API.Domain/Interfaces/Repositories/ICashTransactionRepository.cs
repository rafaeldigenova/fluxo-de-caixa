using API.Domain.Entities;

namespace API.Domain.Interfaces.Repositories
{
    public interface ICashTransactionRepository
    {
        Task AddCashTransaction(CashTransaction cashTransaction, CancellationToken cancellationToken);
        Task<CashTransaction?> GetCashTransaction(Guid id, CancellationToken cancellationToken);
        Task<(int TotalCount, IEnumerable<CashTransaction> Items)> GetPaginatedCashTransactions(int page, int pageSize, CancellationToken cancelationToken);
    }
}
