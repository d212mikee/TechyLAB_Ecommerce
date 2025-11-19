using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Objects;

namespace LogicLayer
{
    public class StoreManagement : IStoreManagement
    {
        private readonly IStoreData storeData;
        private Discount discount = new Discount();

        public StoreManagement(IStoreData storeData)
        {
            this.storeData = storeData;
        }

        public void AddDevice(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        {
            Product device = new Device(productName, dimensions, price, description, productType, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.AddDevice(device);

        }

        public void AddAccessories(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String material, String fragility)
        {
            Product accessories = new Accessories(productName, dimensions, price, description, productType, stockAmount, image, material, fragility);
            storeData.AddAccessories(accessories);


        }

        public void RemoveProduct(int productID)
        {
            Product product = new Product(productID);
            storeData.RemoveProduct(product);
            
        }

        public void DecreaseStock(int productID)
        {
            Product product = new Product(productID);
            storeData.DecreaseStock(product);
        }

        public List<Product>GetAllProducts()
        { 
            return storeData.GetAllProducts();
        }

        public async Task<List<Product>> GetAllDevices()
        {
            return await storeData.GetAllDevices();
        }

        public async Task<List<Product>> GetAllAccessories()
        {
            return await storeData.GetAllAccessories();
        }

        public void UpdateDevice(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        {
            Product device = new Device(productID, productName, dimensions, price, description, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.UpdateDevice(device);

        }

        public void UpdateAccessories(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, string image, String material, String fragility)
        {
            Product accessories = new Accessories(productID, productName, dimensions, price, description, stockAmount, image, material, fragility);
            storeData.UpdateAccessories(accessories);

        }

        public ProductDetails GetDeviceDetails(int productID)
        {  
            return storeData.GetDeviceDetails(productID);
        }

        public ProductDetails GetDeviceDetails(string productName)
        {
            return storeData.GetDeviceDetails(productName);
        }

        public ProductDetails GetAccessoriesDetails(string productName)
        {
            return storeData.GetAccessoriesDetails(productName);
        }

        public DataRow GetDeviceById(int productID)
        {
            return storeData.GetDeviceById(productID);
        }
        public DataRow GetAccessoriesById(int productID)
        {
            return storeData.GetAccessoriesById(productID);
        }

        public int GetProductID(string productName)
        {
            return storeData.GetProductID(productName);
        }

        public void ApplyDiscountToProduct(int productID, string discountType)
        {
            var product = storeData.GetProductByID(productID); // Get product details
            decimal discountedPrice;

            // Apply the discount based on type
            switch (discountType)
            {
                case "BlackFriday":
                    discountedPrice = discount.blackFriday(product);
                    break;
                case "YearEnd":
                    discountedPrice = discount.yearEnd(product);
                    break;
                case "HolidaySpecial":
                    discountedPrice = discount.holidaySpecial(product);
                    break;
                default:
                    throw new ArgumentException("Invalid discount type.");
            }

            
            storeData.UpdateProductPrice(productID, discountedPrice);
        }

        public void ResetToOriginalPrice(int productID)
        {
            var product = storeData.GetProductByID(productID);
            storeData.UpdateProductPrice(productID, product.Price); // Reset to original
        }

    }
}
