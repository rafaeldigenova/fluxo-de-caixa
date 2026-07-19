using API.Domain.Common;
using API.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace API.Domain.Events
{
    public class CashTransactionCreatedDomainEvent : BaseEvent
    {
        public CashTransaction CashTransaction { get; set; }
        public CashTransactionCreatedDomainEvent(CashTransaction cashTransaction) => CashTransaction = cashTransaction;
    }
}
