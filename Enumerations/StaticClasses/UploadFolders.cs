using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.StaticClasses
{
    public static class UploadFolders
    {
        /// <summary>
        ///     Uploads folders which inside wwwwrooot/uploads/
        /// </summary>

        public static class PurchaseOrders
        {
            public static readonly string PurchaseOrder = "PurchaseOrders";
            public static readonly string Attachments = "PurchaseOrders/Attachments";
        }

        public static class PurchaseInvoices
        {
            public static readonly string PurchaseInvoice = "PurchaseInvoices";
            public static readonly string Attachments = "PurchaseInvoices/Attachments";
        }

        public static class PurchaseReturns
        {
            public static readonly string PurchaseReturn = "PurchaseReturns";
            public static readonly string Attachments = "PurchaseReturns/Attachments";
        }
    }
}
