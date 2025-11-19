using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.ManagementInterfaces
{
    public interface IOrderManagement
    {
        void AddToCart(int userID, int productID);


    }
}
