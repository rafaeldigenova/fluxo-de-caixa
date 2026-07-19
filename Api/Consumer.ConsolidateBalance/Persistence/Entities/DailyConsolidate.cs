using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Consumer.ConsolidateBalance.Persistence.Entities
{
    public class DailyConsolidate
    {
        [Key]
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
