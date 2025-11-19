using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Objects
{
    public class Discount
    {
        public decimal blackFriday(Product product)
        {
            return product.Price * 0.5m;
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
