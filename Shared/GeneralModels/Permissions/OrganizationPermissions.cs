using Common.Enumerations.Permissions;
using System.Reflection;

namespace Shared.GeneralModels.Permissions
{
    public static class OrganizationPermissions
    {

        // Template for generating module permissions
        public static class ModulePermissions
        {
            public static string GetPermission(string moduleName, StandardOperations operation)
            {
                return $"{PermissionKeyWord.Permission}.{moduleName}.{operation}";
            }
    
        }

        public static List<string> GenerateAllPermissions()
        {
            var allPermissions = new List<string>();

            // Get all permission classes
            var modules = typeof(OrganizationPermissions).GetNestedTypes()
                .Where(t => t.IsClass && t != typeof(ModulePermissions));

            foreach (var module in modules)
            {
                var fields = module.GetFields(BindingFlags.Public | BindingFlags.Static);
                allPermissions.AddRange(fields.Select(f => (string)f.GetValue(null)));
            }

            return allPermissions.Distinct().ToList();
        }

        // This will be used on the controller

        public static class ChartOfAccounts
        {
            public const string View = $"{PermissionKeyWord.Permission}.ChartOfAccounts.View";
            public const string Save = $"{PermissionKeyWord.Permission}.ChartOfAccounts.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.ChartOfAccounts.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.ChartOfAccounts.Approve";
        }


        public static class JournalEntries
        {
            public const string View = $"{PermissionKeyWord.Permission}.JournalEntries.View";
            public const string Save = $"{PermissionKeyWord.Permission}.JournalEntries.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.JournalEntries.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.JournalEntries.Approve";
        }

        public static class OrganizationAccountingSettings
        {
            public const string View = $"{PermissionKeyWord.Permission}.OrganizationAccountingSettings.View";
            public const string Save = $"{PermissionKeyWord.Permission}.OrganizationAccountingSettings.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.OrganizationAccountingSettings.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.OrganizationAccountingSettings.Approve";
        }


        public static class Categories
        {
            public const string View = $"{PermissionKeyWord.Permission}.Categories.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Categories.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Categories.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Categories.Approve";
        }


        public static class Customers
        {
            public const string View = $"{PermissionKeyWord.Permission}.Customers.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Customers.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Customers.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Customers.Approve";
        }



        public static class CustomersVouchers
        {
            public const string View = $"{PermissionKeyWord.Permission}.CustomersVouchers.View";
            public const string Save = $"{PermissionKeyWord.Permission}.CustomersVouchers.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.CustomersVouchers.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.CustomersVouchers.Approve";
        }   


        public static class InventoryCounts
        {
            public const string View = $"{PermissionKeyWord.Permission}.InventoryCounts.View";
            public const string Save = $"{PermissionKeyWord.Permission}.InventoryCounts.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.InventoryCounts.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.InventoryCounts.Approve";
        }

        public static class InventoryTransactions
        {
            public const string View = $"{PermissionKeyWord.Permission}.InventoryTransactions.View";
            public const string Save = $"{PermissionKeyWord.Permission}.InventoryTransactions.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.InventoryTransactions.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.InventoryTransactions.Approve";
        }

        public static class PaymentTerms
        {
            public const string View = $"{PermissionKeyWord.Permission}.PaymentTerms.View";
            public const string Save = $"{PermissionKeyWord.Permission}.PaymentTerms.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.PaymentTerms.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.PaymentTerms.Approve";
        }

        public static class Products
        {
            public const string View = $"{PermissionKeyWord.Permission}.Products.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Products.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Products.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Products.Approve";
        }

        public static class PurchaseInvoices
        {
            public const string View = $"{PermissionKeyWord.Permission}.PurchaseInvoices.View";
            public const string Save = $"{PermissionKeyWord.Permission}.PurchaseInvoices.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.PurchaseInvoices.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.PurchaseInvoices.Approve";
        }

        public static class PurchaseOrders
        {
            public const string View = $"{PermissionKeyWord.Permission}.PurchaseOrders.View";
            public const string Save = $"{PermissionKeyWord.Permission}.PurchaseOrders.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.PurchaseOrders.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.PurchaseOrders.Approve";
        }

        public static class PurchaseReturns
        {
            public const string View = $"{PermissionKeyWord.Permission}.PurchaseReturns.View";
            public const string Save = $"{PermissionKeyWord.Permission}.PurchaseReturns.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.PurchaseReturns.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.PurchaseReturns.Approve";
        }

        public static class SalesInvoices
        {
            public const string View = $"{PermissionKeyWord.Permission}.SalesInvoices.View";
            public const string Save = $"{PermissionKeyWord.Permission}.SalesInvoices.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.SalesInvoices.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.SalesInvoices.Approve";
        }

        public static class SalesQuotes
        {
            public const string View = $"{PermissionKeyWord.Permission}.SalesQuotes.View";
            public const string Save = $"{PermissionKeyWord.Permission}.SalesQuotes.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.SalesQuotes.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.SalesQuotes.Approve";
        }

        public static class SalesReturns
        {
            public const string View = $"{PermissionKeyWord.Permission}.SalesReturns.View";
            public const string Save = $"{PermissionKeyWord.Permission}.SalesReturns.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.SalesReturns.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.SalesReturns.Approve";
        }

        public static class Suppliers
        {
            public const string View = $"{PermissionKeyWord.Permission}.Suppliers.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Suppliers.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Suppliers.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Suppliers.Approve";
        }

        public static class SuppliersVouchers
        {
            public const string View = $"{PermissionKeyWord.Permission}.SuppliersVouchers.View";
            public const string Save = $"{PermissionKeyWord.Permission}.SuppliersVouchers.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.SuppliersVouchers.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.SuppliersVouchers.Approve";
        }

        public static class Taxes
        {
            public const string View = $"{PermissionKeyWord.Permission}.Taxes.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Taxes.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Taxes.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Taxes.Approve";
        }

        public static class Units
        {
            public const string View = $"{PermissionKeyWord.Permission}.Units.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Units.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Units.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Units.Approve";
        }

        public static class Warehouses
        {
            public const string View = $"{PermissionKeyWord.Permission}.Warehouses.View";
            public const string Save = $"{PermissionKeyWord.Permission}.Warehouses.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.Warehouses.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.Warehouses.Approve";
        }

        public static class WarehouseTransfers
        {
            public const string View = $"{PermissionKeyWord.Permission}.WarehouseTransfers.View";
            public const string Save = $"{PermissionKeyWord.Permission}.WarehouseTransfers.Save";
            public const string Delete = $"{PermissionKeyWord.Permission}.WarehouseTransfers.Delete";
            public const string Approve = $"{PermissionKeyWord.Permission}.WarehouseTransfers.Approve";
        }

        public static class Dashboard
        {
            public const string View = $"{PermissionKeyWord.Permission}.Dashboard.View";
        }
    }
}
