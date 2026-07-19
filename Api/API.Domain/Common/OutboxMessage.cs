
using System.ComponentModel.DataAnnotations;

namespace API.Domain.Common
{
    public class OutboxMessage
    {

        [Key]
        public Guid Id { get; set; }
        public required string Payload { get; set; }
        public required string Type { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public DateTime? ProcessedAtUtc { get; set; }
        public string? Error { get; set; }
    }
}
