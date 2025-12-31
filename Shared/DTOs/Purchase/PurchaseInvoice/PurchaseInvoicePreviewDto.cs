using Shared.DTOs.Accounting.ChartOfAccount;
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
        public PurchaseInvoiceDetailsDto InvoiceDetails { get; set; } = new();

        //For Payments
        public SupplierPaymentVoucherDto SupplierPaymentVoucher { get; set; } = new();
        public IEnumerable<VwSupplierPaymentDetailDto> SupplierPayments { get; set;} = new List<VwSupplierPaymentDetailDto>();
        public IEnumerable<PurchaseReturnUsageDto> PurchaseReturnUsages { get; set;} = new List<PurchaseReturnUsageDto>();
    }
}
