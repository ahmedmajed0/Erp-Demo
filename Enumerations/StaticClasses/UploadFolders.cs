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

        public static class SalesReturns
        {
            public static readonly string SalesReturn = "SalesReturns";
            public static readonly string Attachments = "SalesReturns/Attachments";
        }

        public static class SalesQuotes
        {
            public static readonly string SalesQuote = "SalesQuotes";
            public static readonly string Attachments = "SalesQuotes/Attachments";
        }

        public static class SalesInvoices
        {
            public static readonly string SalesInvoice = "SalesInvoices";
            public static readonly string Attachments = "SalesInvoices/Attachments";
        }

    }
}
