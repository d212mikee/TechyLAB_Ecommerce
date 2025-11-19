using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class StoreManagement
    {
        private readonly IstoreData storeData;

        public StoreManagement(IstoreData storeData) 
        {
            this.storeData = storeData;
        }

        public void AddDevice(String productName, String dimensions, decimal price, String description, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        {
            Product device = new Device(productName, dimensions, price, description, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.AddDevice(device);
            
        }

        public void AddAccessories(String productName, String dimensions, decimal price, String description, String material, String fragility)
        {
            Product accessories = new Accessories(productName, dimensions, price, description, material, fragility);
            storeData.AddDevice(accessories);

        }
    }
}
