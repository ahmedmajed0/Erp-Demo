using Shared.GeneralModels.ResultModels.Shared.GeneralModels.ResultModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Contracts.Services.Purchase.SupplierPayment
{
    public interface ISupplierPaymentDocumentService
    {
        Task<PdfResult> GeneratePdfAsync(Guid paymentId);
    }
}
