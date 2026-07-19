using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Outbox.Processor.Messaging
{
    public interface IRabbitMqPublisher
    {
        Task PublishAsync(string messageType, string payload, CancellationToken ct);
    }
}
