using Common.Enumerations;
using Common.Enumerations.Accounting;
using Common.Enumerations.Inventory;
using Common.Enumerations.Payment;
using Common.Enumerations.Purchase.PurchaseInvoice;
using Common.Enumerations.Purchase.PurchaseOrder;
using Common.Enumerations.Purchase.PurchaseReturn;
using Common.Enumerations.Transfer;
using Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Common.Extensions
{
    public static class EnumExtensions
    {
        public static string GetDisplayName(this Enum enumValue)
        {
            return enumValue.GetType()
                .GetMember(enumValue.ToString())
                .First()
                .GetCustomAttribute<DisplayAttribute>()
                ?.GetName() ?? enumValue.ToString();
        }

        // Specific methods for your enums using resource files
        public static string GetLocalizedName(this AccountCategory category)
        {
            return category switch
            {
                AccountCategory.Assets => ErpResources.Assets,
                AccountCategory.Liabilities => ErpResources.Liabilities,
                AccountCategory.Equity => ErpResources.Equity,
                AccountCategory.Income => ErpResources.Revenue,
                AccountCategory.Expense => ErpResources.Expenses,
                _ => category.ToString()
            };
        }

        public static string GetLocalizedName(this AccountNature nature)
        {
            return nature switch
            {
                AccountNature.Debit => ErpResources.Debit,
                AccountNature.Credit => ErpResources.Credit,
                _ => nature.ToString()
            };
        }

        public static string GetLocalizedName(this ActivationStatus status)
        {
            return status switch
            {
                ActivationStatus.Active => ErpResources.Active,
                ActivationStatus.Inactive => ErpResources.Inactive,
                _ => status.ToString()
            };
        }
        

        public static string GetLocalizedName(this PaymentType type)
        {
            return type switch
            {
                PaymentType.Payment => ErpResources.PaymentToSupplier,
                PaymentType.Refund => ErpResources.RefundFromSupplier,
                _ => type.ToString()
            };
        }


        

        public static string GetLocalizedName(this TransferStatus status)
        {
            return status switch
            {
                TransferStatus.InProgress => GeneralResources.InProgress,
                TransferStatus.Cancelled => GeneralResources.Cancelled,
                TransferStatus.Received => GeneralResources.Received,
                _ => status.ToString()
            };
        }

        public static string GetLocalizedName(this AccountStatus status)
        {
            return status switch
            {
                AccountStatus.Active => ErpResources.Active,
                AccountStatus.Archived => ErpResources.Archive,
                _ => status.ToString()
            };
        }

        public static string GetLocalizedName(this InvoiceReturnStatus status)
        {
            return status switch
            {
                InvoiceReturnStatus.Unused => ErpResources.UnUsed,
                InvoiceReturnStatus.PartiallyUsed => ErpResources.PartiallyUsed,
                InvoiceReturnStatus.FullyUsed => ErpResources.FullyUsed,
                _ => status.ToString()
            };
        }

        
        public static string GetLocalizedName(this InventoryTransactionType type)
        {
            return type switch
            {
                InventoryTransactionType.OpeningBalance => ErpResources.OpeningBalance,
                InventoryTransactionType.Purchase => ErpResources.Purchase,
                InventoryTransactionType.ManualAdding => ErpResources.ManualAdd,
                InventoryTransactionType.ManualRemoving => ErpResources.ManualRemove,
                _ => type.ToString()
            };
        }

        public static string GetLocalizedName(this DocumentStatus status)
        {
            return status switch
            {
                DocumentStatus.Draft => ErpResources.Draft,
                DocumentStatus.Approved => ErpResources.Approved,
                _ => status.ToString()
            };
        }

        public static string GetLocalizedName(this PurchaseOrderStatus status)
        {
            return status switch
            {
                PurchaseOrderStatus.Draft => ErpResources.Draft,
                PurchaseOrderStatus.Approved => ErpResources.Approved,
                PurchaseOrderStatus.Invoiced => ErpResources.Invoiced,
                PurchaseOrderStatus.Cancelled => ErpResources.Cancelled,
                _ => status.ToString()
            };
        }

        public static string GetLocalizedName(this PaymentStatus status)
        {
            return status switch
            {
                PaymentStatus.Unpaid => ErpResources.Unpaid,
                PaymentStatus.PartiallyPaid => ErpResources.PartiallyPaid,
                PaymentStatus.FullyPaid => ErpResources.FullyPaid,
                _ => status.ToString()
            };
        }

        public static string GetLocalizedName(this InventoryCountType type)
        {
            return type switch
            {
                InventoryCountType.Draft => ErpResources.Draft,
                InventoryCountType.Approved => ErpResources.Approved,
                _ => type.ToString()
            };
        }
    }
}
