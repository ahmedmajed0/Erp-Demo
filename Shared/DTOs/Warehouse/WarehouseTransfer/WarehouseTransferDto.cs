using Common.Enumerations.Transfer;
using Common.Extensions;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Shared.DTOs.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Warehouse.WarehouseTransfer
{
    public class WarehouseTransferDto : BaseDto
    {
        public Guid SourceId { get; set; }
        public Guid DestinationId { get; set; }
        [ValidateNever]
        public string TransferNumber { get; set; } = null!;
        //public decimal Quantity { get; set; }
        public DateTime TransferDateUTC { get; set; } = DateTime.Now; // and before i mapp it to the entity i will convert to utc
        public Guid OrganizationId { get; set; }
        public TransferStatus Status { get; set; }
    }
}
