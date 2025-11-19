using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public interface IStoreManagement
    {
        void AddDevice(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU);
        void AddAccessories(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String material, String fragility);
        void RemoveProduct(int productID);
        List<Product> GetAllProducts();
        List<Product> GetAllProductsForDesktop();
        Task<List<Product>> GetAllDevices();
        Task<List<Product>> GetAllAccessories();
        void UpdateDevice(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU);
        void UpdateAccessories(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, string image, String material, String fragility);
        ProductDetails GetDeviceDetails(int productID);
        ProductDetails GetDeviceDetails(string productName);
        ProductDetails GetAccessoriesDetails(string productName);
        DataRow GetDeviceById(int productID);
        DataRow GetAccessoriesById(int productID);
        int GetProductID(string productName);
        void DecreaseStock(int productID);
        void ReturnStock(int productID);
        void ApplyDiscountToProduct(int productID, IDiscountType discountType);
        void ResetToOriginalPrice(int productID);
        Task<(List<Product> Products, int TotalProducts)> GetAllFilteredDevices(string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage);
        Task<(List<Product> Products, int TotalProducts)> GetAllFilteredAccessories(string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage);
        List<string> GetAllDeviceCPUs();
        List<string> GetAllDeviceGPUs();
        void UpdateDeviceCPUTable();
        void UpdateDeviceGPUTable();
        List<(int CPUID, string CPU)> GetDeviceCPUList();
        List<(int GPUID, string GPU)> GetDeviceGPUList();
        void AddEquivalentCPU(int CPUID, int equivalentCPUID);
        void AddEquivalentGPU(int GPUID, int equivalentGPUID);
        List<(int equivalentID, int equivalentCPUID, string CPU)> GetEquivalentCPUList(int CPUID);
        List<(int equivalentID, int equivalentGPUID, string GPU)> GetEquivalentGPUList(int GPUID);
        DataTable GetCPUnameById(int CPUID);
        DataTable GetGPUnameById(int GPUID);
        void RemoveEquivalentCPU(int equivalentID);
        void RemoveEquivalentGPU(int equivalentID);
        bool IsStockAvailable(int productID);
        List<Product> SearchProducts(string searchName);







    }
}
