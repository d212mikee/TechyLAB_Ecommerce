using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;

namespace LogicLayer
{
    public class StoreManagement : IStoreManagement
    {
        private readonly IStoreData storeData;
        private readonly IOrderData orderData;


        public StoreManagement(IStoreData storeData, IOrderData orderData)
        {
            this.storeData = storeData;
            this.orderData = orderData;
        }

        public void AddDevice(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        {
            if (string.IsNullOrWhiteSpace(productName) || productName.Length < 6)
            {
                throw new ArgumentException("ProductName must be at least 6 characters long.");
            }
            if (string.IsNullOrWhiteSpace(dimensions) || dimensions.Length < 4)
            {
                throw new ArgumentException("ProductName must be at least 4 characters long.");
            }
            if (price <= 0)
            {
                throw new ArgumentException("Price must be entered");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                throw new ArgumentException("Description must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(screenSize) || description.Length < 4)
            {
                throw new ArgumentException("Screen Size must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(resolution) || resolution.Length < 3)
            {
                throw new ArgumentException("Resolution must be at least 3 characters long.");
            }
            if (string.IsNullOrWhiteSpace(storage) || storage.Length < 3)
            {
                throw new ArgumentException("Storage must be at least 3 characters long.");
            }
            if (string.IsNullOrWhiteSpace(RAM) || RAM.Length < 3)
            {
                throw new ArgumentException("RAM must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(CPU) || CPU.Length < 4)
            {
                throw new ArgumentException("CPU must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(GPU) || GPU.Length < 4)
            {
                throw new ArgumentException("GPU must be at least 4 characters long.");
            }

            Product device = new Device(productName, dimensions, price, description, productType, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.AddDevice(device);

        }

        public void AddAccessories(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String material, String fragility)
        {
            if (string.IsNullOrWhiteSpace(productName) || productName.Length < 6)
            {
                throw new ArgumentException("ProductName must be at least 6 characters long.");
            }
            if (string.IsNullOrWhiteSpace(dimensions) || dimensions.Length < 4)
            {
                throw new ArgumentException("ProductName must be at least 4 characters long.");
            }
            if (price <= 0)
            {
                throw new ArgumentException("Price must be entered");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                throw new ArgumentException("Description must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(material) || material.Length < 4)
            {
                throw new ArgumentException("Material must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(fragility) || fragility.Length < 2)
            {
                throw new ArgumentException("Fragility must be at least 2 characters long.");
            }

            Product accessories = new Accessories(productName, dimensions, price, description, productType, stockAmount, image, material, fragility);
            storeData.AddAccessories(accessories);

        }

        public void RemoveProduct(int productID)
        {
            if (productID == 0)
            {
                throw new ArgumentException("ProductID not found");
            }
            Product product = new Product(productID);
            storeData.RemoveProduct(product);

        }

        public void DecreaseStock(int productID)
        {
            if (productID == 0)
            {
                throw new ArgumentException("ProductID not found");
            }
            Product product = new Product(productID);
            storeData.DecreaseStock(product);
        }

        public void ReturnStock(int productID)
        {
            if (productID == 0)
            {
                throw new ArgumentException("ProductID not found");
            }
            Product product = new Product(productID);
            storeData.ReturnStock(product);
        }

        public List<Product> GetAllProducts()
        {
            return storeData.GetAllProducts();
        }

        public List<Product> GetAllProductsForDesktop()
        {
            return storeData.GetAllProductsForDesktop();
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
            if (string.IsNullOrWhiteSpace(productName) || productName.Length < 6)
            {
                throw new ArgumentException("ProductName must be at least 6 characters long.");
            }
            if (string.IsNullOrWhiteSpace(dimensions) || dimensions.Length < 4)
            {
                throw new ArgumentException("ProductName must be at least 4 characters long.");
            }
            if (price <= 0)
            {
                throw new ArgumentException("Price must be entered");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                throw new ArgumentException("Description must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(screenSize) || description.Length < 4)
            {
                throw new ArgumentException("Screen Size must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(resolution) || resolution.Length < 3)
            {
                throw new ArgumentException("Resolution must be at least 3 characters long.");
            }
            if (string.IsNullOrWhiteSpace(storage) || storage.Length < 3)
            {
                throw new ArgumentException("Storage must be at least 3 characters long.");
            }
            if (string.IsNullOrWhiteSpace(RAM) || RAM.Length < 3)
            {
                throw new ArgumentException("RAM must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(CPU) || CPU.Length < 4)
            {
                throw new ArgumentException("CPU must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(GPU) || GPU.Length < 4)
            {
                throw new ArgumentException("GPU must be at least 4 characters long.");
            }
            Product device = new Device(productID, productName, dimensions, price, description, stockAmount, image, screenSize, resolution, storage, RAM, CPU, GPU);
            storeData.UpdateDevice(device);

        }

        public void UpdateAccessories(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, string image, String material, String fragility)
        {
            if (string.IsNullOrWhiteSpace(productName) || productName.Length < 6)
            {
                throw new ArgumentException("ProductName must be at least 6 characters long.");
            }
            if (string.IsNullOrWhiteSpace(dimensions) || dimensions.Length < 4)
            {
                throw new ArgumentException("ProductName must be at least 4 characters long.");
            }
            if (price <= 0)
            {
                throw new ArgumentException("Price must be entered");
            }
            if (string.IsNullOrWhiteSpace(description) || description.Length < 10)
            {
                throw new ArgumentException("Description must be at least 10 characters long.");
            }
            if (string.IsNullOrWhiteSpace(material) || material.Length < 4)
            {
                throw new ArgumentException("Material must be at least 4 characters long.");
            }
            if (string.IsNullOrWhiteSpace(fragility) || fragility.Length < 2)
            {
                throw new ArgumentException("Fragility must be at least 2 characters long.");
            }

            Product accessories = new Accessories(productID, productName, dimensions, price, description, stockAmount, image, material, fragility);
            storeData.UpdateAccessories(accessories);

        }

        public ProductDetails GetDeviceDetails(int productID)
        {
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            return storeData.GetDeviceDetails(productID);
        }

        public ProductDetails GetDeviceDetails(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be null or empty.");

            return storeData.GetDeviceDetails(productName);
        }

        public ProductDetails GetAccessoriesDetails(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be null or empty.");

            return storeData.GetAccessoriesDetails(productName);
        }

        public DataRow GetDeviceById(int productID)
        {
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            return storeData.GetDeviceById(productID);
        }
        public DataRow GetAccessoriesById(int productID)
        {
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            return storeData.GetAccessoriesById(productID);
        }

        public int GetProductID(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                throw new ArgumentException("Product name cannot be null or empty.");

            return storeData.GetProductID(productName);
        }

        public void ApplyDiscountToProduct(int productID, IDiscountType discountType)
        {
            var product = storeData.GetProductByID(productID);
            if (product == null)
            {
                throw new Exception("Product Not Found");
            }
            decimal discountedPrice = discountType.ApplyDiscount(product);

            storeData.UpdateProductPrice(productID, discountedPrice);
        }

        

        public void ResetToOriginalPrice(int productID)
        {
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            storeData.ResetPriceToOriginal(productID); // Reset to original
        }

        public List<Product> GetPurchasedProducts()
        {
            return storeData.GetPurchasedProducts();
        }

        public List<Product> GetRatedProducts()
        { 
            return storeData.GetRatedProducts();
        }

        


        public List<OrderList> GetOrderHistoryByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID);
            return orderData.GetOrderHistoryByUserID(person);
        }




        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredDevices(
        string searchQuery,decimal? minPrice,decimal? maxPrice,string sortOrder,int pageSize,int currentPage)
        {
            return await storeData.GetAllFilteredDevices(searchQuery, minPrice, maxPrice, sortOrder, pageSize, currentPage);
        }

        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredAccessories(
       string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage)
        {
            return await storeData.GetAllFilteredAccessories(searchQuery, minPrice, maxPrice, sortOrder, pageSize, currentPage);
        }

        public List<string> GetAllDeviceCPUs()
        {
            var cpus = storeData.GetAllDeviceCPUs();
            if (cpus == null || !cpus.Any())
                throw new Exception("No CPUs found.");

            return cpus;
        }

        public List<string> GetAllDeviceGPUs()
        {
            var gpus = storeData.GetAllDeviceGPUs();
            if (gpus == null || !gpus.Any())
                throw new Exception("No GPUs found.");

            return gpus;
        }

        public void UpdateDeviceCPUTable()
        {
            storeData.UpdateDeviceCPUTable();
        }

        public void UpdateDeviceGPUTable()
        {
            storeData.UpdateDeviceGPUTable();
        }

        public List<(int CPUID, string CPU)> GetDeviceCPUList()
        {
            return storeData.GetDeviceCPUList();
        }

        public List<(int GPUID, string GPU)> GetDeviceGPUList()
        {
            return storeData.GetDeviceGPUList();
        }

        public List<(int equivalentID, int equivalentCPUID, string CPU)> GetEquivalentCPUList(int CPUID)
        {
            if (CPUID <= 0)
                throw new ArgumentException("Invalid CPU ID.");

            return storeData.GetEquivalentCPUList(CPUID);
        }

        public List<(int equivalentID, int equivalentGPUID, string GPU)> GetEquivalentGPUList(int GPUID)
        {
            if (GPUID <= 0)
                throw new ArgumentException("Invalid GPU ID.");

            return storeData.GetEquivalentGPUList(GPUID);
        }

        public void AddEquivalentCPU(int CPUID, int equivalentCPUID)
        {
            if (CPUID <= 0 || equivalentCPUID <= 0)
                throw new ArgumentException("CPU IDs must be greater than zero.");

            storeData.AddEquivalentCPU(CPUID, equivalentCPUID);
        }

        public void AddEquivalentGPU(int GPUID, int equivalentGPUID)
        {
            if (GPUID <= 0 || equivalentGPUID <= 0)
                throw new ArgumentException("CPU IDs must be greater than zero.");

            storeData.AddEquivalentGPU(GPUID, equivalentGPUID);
        }

        public DataTable GetCPUnameById(int CPUID)
        {
            if (CPUID <= 0)
                throw new ArgumentException("Invalid CPU ID.");

            return storeData.GetCPUnameById(CPUID);
        }

        public DataTable GetGPUnameById(int GPUID)
        {
            if (GPUID <= 0)
                throw new ArgumentException("Invalid GPU ID.");

            return storeData.GetGPUnameById(GPUID);
        }

        public void RemoveEquivalentCPU(int equivalentID)
        {
            if (equivalentID <= 0)
                throw new ArgumentException("Invalid equivalent CPU ID.");

            storeData.RemoveEquivalentCPU(equivalentID);
        }

        public void RemoveEquivalentGPU(int equivalentID)
        {
            if (equivalentID <= 0)
                throw new ArgumentException("Invalid equivalent GPU ID.");

            storeData.RemoveEquivalentGPU(equivalentID);
        }

        public bool IsStockAvailable(int productID)
        {
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            return storeData.IsStockAvailable(productID);
        }

        public List<Product> SearchProducts(string searchName)
        {
           return storeData.SearchProducts(searchName);  
        }



    }
}
