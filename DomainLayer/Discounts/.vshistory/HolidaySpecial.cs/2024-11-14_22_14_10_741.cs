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
            decimal discountPrice;
            if (product is Device)
                discountPrice = product.Price * 0.5m; // 50% discount
            else if (product is Accessories)
                discountPrice = product.Price * 0.4m; // 60% discount
            else
                discountPrice = product.Price;

            Console.WriteLine($"Discounted Price Calculated: {discountPrice}");
            return discountPrice;
        }
    }
}
