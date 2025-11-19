using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Objects
{
    public class Discount : IDiscountType
    {
        public decimal blackFriday(Product product)
        {
            if (product is Device)
            {
                return product.Price * 50 / 100;
            }
            if (product is Accessories)
            {
                return product.Price * 60 / 100;
            }
            return product.Price;
        }

        public decimal yearEnd(Product product)
        {
            return product.Price * 0.6m;
        }

        public decimal holidaySpecial(Product product)
        {
            return product.Price * 0.75m;
        }

    }
}
