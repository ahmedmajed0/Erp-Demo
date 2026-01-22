using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Enumerations.Product
{
    public enum ProductType
    {
        InventoryProduct = 1,      // منتج مخزني (سلعة عادية)
        NonInventoryProduct = 2,   // منتج غير مخزني (رقمي، أمانة، إلخ)
        Service = 3                // خدمة
    }
}
