using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Interfaces
{
    public interface IDiscountType
    {
        decimal newUser(Product product);
        decimal blackFriday(Product product);
        decimal yearEnd(Product product);
        decimal holidaySpecial(Product product);

    }
}
