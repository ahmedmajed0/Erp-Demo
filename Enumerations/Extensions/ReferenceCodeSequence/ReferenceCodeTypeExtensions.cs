using Common.Enumerations.ReferenceCodeCounter;
using Common.StaticClasses;

namespace Common.Extensions.ReferenceCodeSequence
{
    public static class ReferenceCodeTypeExtensions
    {
        private static readonly Dictionary<ReferenceCodeType, string> _prefixes = new()
        {
            { ReferenceCodeType.Supplier,        ReferenceCodePrefixes.Supplier },
            { ReferenceCodeType.Customer,        ReferenceCodePrefixes.Customer },
            { ReferenceCodeType.JournalEntry, ReferenceCodePrefixes.JournalEntry  },
            { ReferenceCodeType.PurchaseOrder, ReferenceCodePrefixes.PurchaseOrder  },
            { ReferenceCodeType.PurchaseInvoice, ReferenceCodePrefixes.PurchaseInvoice  },
            { ReferenceCodeType.PurchaseReturn, ReferenceCodePrefixes.PurchaseReturn  },
            { ReferenceCodeType.SupplierPayment, ReferenceCodePrefixes.SupplierPayment  },
            { ReferenceCodeType.SalesQuote, ReferenceCodePrefixes.SalesQuote  },
            { ReferenceCodeType.SalesInvoice, ReferenceCodePrefixes.SalesInvoice  },
            { ReferenceCodeType.SalesReturn, ReferenceCodePrefixes.SalesReturn  },
            //{ ReferenceType.SalesInvoice,    "SI"  },
        };

        public static string GetPrefix(this ReferenceCodeType type)
        {
            if (_prefixes.TryGetValue(type, out var prefix))
                return prefix;

            throw new InvalidOperationException(
                $"No prefix configured for ReferenceType '{type}'.");
        }
    }
}
