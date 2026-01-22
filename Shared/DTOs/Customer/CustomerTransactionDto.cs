using Common.Enumerations.Accounting;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Customer
{
    public class CustomerTransactionDto : BaseDto
    {
        public Guid CustomerId { get; set; }
        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public TransactionType TransactionType { get; set; }
        public TransactionSourceType SourceType { get; set; }
        public Guid? SourceId { get; set; }
        public string? Description { get; set; }
    }
}
