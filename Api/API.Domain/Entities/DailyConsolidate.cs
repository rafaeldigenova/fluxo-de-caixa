using System.ComponentModel.DataAnnotations;

namespace API.Domain.Entities
{
    public class DailyConsolidate
    {
        [Key]
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
    }
}
