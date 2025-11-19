using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IstoreManagement
    {
        void AddDevice(Product device);
        void AddAccessories(Product accessories);
        void RemoveProduct(Product product);


    }
}
