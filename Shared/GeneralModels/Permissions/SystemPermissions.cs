using Common.Enumerations.Permissions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Shared.GeneralModels.Permissions
{
    public static class SystemPermissions
    {
        // Template for generating module permissions
        public static class ModulePermissions
        {
            public static string GetPermission(string moduleName, StandardOperations operation)
            {
                return $"{PermissionKeyWord.Permission}.{moduleName}.{operation}";
            }

            public static string GetCustomPermission(string moduleName, string customOperation)
            {
                return $"{PermissionKeyWord.Permission}.{moduleName}.{customOperation}";
            }
        }

        public static List<string> GenerateAllPermissions()
        {
            var allPermissions = new List<string>();

            // Get all permission classes
            var modules = typeof(SystemPermissions).GetNestedTypes()
                .Where(t => t.IsClass && t != typeof(ModulePermissions));

            foreach (var module in modules)
            {
                var fields = module.GetFields(BindingFlags.Public | BindingFlags.Static);
                allPermissions.AddRange(fields.Select(f => (string)f.GetValue(null)));
            }

            return allPermissions.Distinct().ToList();
        }

        // This will be used on the controller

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
    }
}
