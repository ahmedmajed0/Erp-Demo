using Common.Enumerations;
using Common.Enumerations.Accounting;
using Common.Enumerations.Payment;
using Resources;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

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



        public static string GetLocalizedName(this AccountStatus status)
        {
            return status switch
            {
                AccountStatus.Active => ErpResources.Active,
                AccountStatus.Archived => ErpResources.Archive,
                _ => status.ToString()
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

        public static string GetLocalizedName(this ExtendedDocumentStatus status)
        {
            return status switch
            {
                ExtendedDocumentStatus.Draft => ErpResources.Draft,
                ExtendedDocumentStatus.Approved => ErpResources.Approved,
                ExtendedDocumentStatus.Invoiced => ErpResources.Invoiced,
                ExtendedDocumentStatus.Cancelled => ErpResources.Cancelled,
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
    }
}
