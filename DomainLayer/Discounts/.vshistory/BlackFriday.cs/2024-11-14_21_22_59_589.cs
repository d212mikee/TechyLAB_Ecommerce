using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Discounts
{
    public class BlackFriday : IDiscountType
    {
        public decimal ApplyDiscount(Product product)
        {
            if (product is Device)
                return product.Price * 0.5m; // 50% discount
            if (product is Accessories)
                return product.Price * 0.4m; // 60% discount

            return product.Price;
        }
    }
}
