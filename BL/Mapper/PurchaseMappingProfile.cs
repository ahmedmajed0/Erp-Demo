using Domains.Entities.Inventory;
using Domains.Entities.Inventory.InventoryCount;
using Domains.Entities.Purchase.PurchaseInvoice;
using Domains.Procedures.Inventory;
using Domains.Views.Inventory;
using Domains.Views.Inventory.InventoryCount;
using Domains.Views.Warehouse;
using Shared.DTOs.Inventory;
using Shared.DTOs.Inventory.InventoryCount;
using Shared.DTOs.Purchase.PurchaseInvoice;
using Shared.DTOs.Purchase.PurchaseOrder;
using Shared.DTOs.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BL.Mapper
{

    public partial class MappingProfile
    {
        private void ConfigurePurchaseMappings()
        {
            //Purchase Invoice
            CreateMap<TbPurchaseInvoice, PurchaseInvoiceDto>().ReverseMap();
            CreateMap<TbPurchaseInvoiceItem, PurchaseInvoiceItemDto>().ReverseMap();

            //Purchase Order
            CreateMap<TbPurchaseInvoice, PurchaseOrderDto>().ReverseMap();
            CreateMap<TbPurchaseInvoiceItem, PurchaseOrderItemDto>().ReverseMap();
        }
    }
}
