
using System.ComponentModel.DataAnnotations;

namespace Outbox.Processor.Persistence.Entities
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
