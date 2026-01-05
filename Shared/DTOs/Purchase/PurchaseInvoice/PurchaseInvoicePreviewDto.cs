using Shared.DTOs.Accounting.ChartOfAccount;
using Shared.DTOs.Attachment;
using Shared.DTOs.Organization;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Purchase.PurchaseReturn;
using Shared.DTOs.Supplier;
using Shared.DTOs.SupplierPaymentVoucher;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared.DTOs.Purchase.PurchaseInvoice
{
    public class PurchaseInvoicePreviewDto
    {
        public VwPurchaseInvoiceDetailDto Invoice { get; set; } = new();
        public List<PurchaseInvoiceItemDto> Items { get; set; } = new List<PurchaseInvoiceItemDto>();
        public List<AttachmentDto> Attachments { get; set; } = new List<AttachmentDto>();

        //For Payments
        public SupplierPaymentVoucherDto SupplierPaymentVoucher { get; set; } = new();
        public IEnumerable<VwSupplierPaymentDetailDto> SupplierPayments { get; set;} = new List<VwSupplierPaymentDetailDto>();
        public IEnumerable<PurchaseReturnUsageDto> PurchaseReturnUsages { get; set;} = new List<PurchaseReturnUsageDto>();
    }
}
