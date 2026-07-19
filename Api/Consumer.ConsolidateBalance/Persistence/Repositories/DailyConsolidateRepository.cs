using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Consumer.ConsolidateBalance.Persistence.Repositories
{
    public class DailyConsolidateRepository
    {
        CashFlowReportingDbContext _context;

        public DailyConsolidateRepository(CashFlowReportingDbContext context)
        {
            _context = context;
        }

        public async Task UpdateDailyConsolidateAsync(DateTimeOffset date, decimal amount)
        {
            var shortDate = date.Date;

            var sql = @"
                MERGE INTO DailyConsolidates AS target
                USING (SELECT @date AS [Date], @amount AS Amount) AS source
                ON (target.[date] = source.[date])
                WHEN MATCHED THEN
                    UPDATE SET target.TotalAmount = target.TotalAmount + @amount
                WHEN NOT MATCHED THEN
                    INSERT ([Date], [TotalAmount]) VALUES (@date, @amount);";

            object[] parameters = {
                new SqlParameter("@date", shortDate),
                new SqlParameter("@amount", amount)
            };

            await _context.Database.ExecuteSqlRawAsync(sql, parameters);
        }
    }
}
