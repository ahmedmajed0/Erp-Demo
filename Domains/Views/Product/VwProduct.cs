using Common.Enumerations.Product;
using Domains.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domains.Views.Product
{
    public class VwProduct : IOrganizationScoped
    {
        public Guid ProductId { get; set; }
        public Guid OrganizationId { get; set; }
        public string ProductName { get; set; } = null!; 
        public string BarCode { get; set; } = null!;
        public decimal SalesPrice { get; set; }
        public decimal PurchasePrice { get; set; }
        public ProductType ProductType { get; set; }
        public bool IsDeleted { get; set; }

        // Unit properties
        public Guid UnitId { get; set; }
        public string UnitNameAr { get; set; } = null!;
        public string UnitNameEn { get; set; } = null!;
    }
}
