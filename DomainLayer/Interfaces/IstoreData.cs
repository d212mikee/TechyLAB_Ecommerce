using DomainLayer.ClassModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace DomainLayer
{
    public interface IStoreData
    {
        void AddDevice(Product device);
        void AddAccessories(Product accessories);
        void RemoveProduct(Product product);
        void UpdateDevice(Product device);
        void UpdateAccessories(Product accessories);
        List<Product> GetAllProducts();
        List<Product> GetAllProductsForDesktop();
        Task<List<Product>> GetAllDevices();
        Task<List<Product>> GetAllAccessories();
        ProductDetails GetDeviceDetails(int productID);
        ProductDetails GetDeviceDetails(string productName);
        ProductDetails GetAccessoriesDetails(string productName);
        DataRow GetDeviceById(int productID);
        DataRow GetAccessoriesById(int productID);
        int GetProductID(string productName);
        void DecreaseStock(Product product);
        void ReturnStock(Product product);
        Product GetProductByID(int productID);
        void UpdateProductPrice(int productID, decimal newPrice);
        void ResetPriceToOriginal(int productID);
        List<Product> GetPurchasedProducts();
        Product GetProductDetailsByID(int productID);
        List<Product> GetRatedProducts();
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
        Task<List<string>> GetEquivalentCPU(string CPU);
        Task<List<string>> GetEquivalentGPU(string GPU);
        bool IsStockAvailable(int productID);
        List<Product> SearchProducts(string searchName);

    }
}

