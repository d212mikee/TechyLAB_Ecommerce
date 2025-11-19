using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Discounts
{
    public class HolidaySpecial : IDiscountType
    {
        public decimal ApplyDiscount(Product product)
        {
            if (product is Device)
                return product.Price * 0.7m; 
            if (product is Accessories)
                return product.Price * 0.6m; 

            return product.Price;
        }
    }
}
