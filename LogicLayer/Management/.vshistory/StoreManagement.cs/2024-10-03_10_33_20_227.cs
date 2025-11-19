using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;

namespace LogicLayer
{
    public class StoreManagement : IstoreManagement
    {
        private readonly IstoreRepository storeRepository;

        public StoreManagement(IstoreRepository storeRepository) 
        {
            this.storeRepository = storeRepository;
        }

        public void AddDevice(String productName, String dimensions, decimal price, String description, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        {
            Product device = new Device(productName, dimensions, price, description, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.AddDevice(device);
            
        }

        public void AddAccessories(String productName, String dimensions, decimal price, String description, int stockAmount, string image, String material, String fragility)
        {
            Product accessories = new Accessories(productName, dimensions, price, description, stockAmount, image, material, fragility);
            storeData.AddAccessories(accessories);
        }

        public void RemoveProduct(int productID)
        {
            Product product = new Product(productID);
            storeData.RemoveProduct(product);

        }
    }
}
