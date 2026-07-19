using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Infrastructure.Messaging
{
    public class RabbitMqOptions
    {
        public const string SectionName = "RabbitMq";

        public string ConnectionString { get; set; } = string.Empty;
        public string ExchangeName { get; set; } = "transactions";
    }
}
