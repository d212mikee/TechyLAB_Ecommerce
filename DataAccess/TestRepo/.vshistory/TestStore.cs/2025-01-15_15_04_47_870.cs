using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;

namespace DataAccess.TestRepo
{
    public class TestStore : IStoreData
    {
        private List<Product> products = new List<Product>();
        private List<Product> purchasedProducts = new List<Product>();
        private List<Product> ratedProducts = new List<Product>();

        

        public void AddDevice(Product device)
        {
            products.Add(device);
        }

        public void AddAccessories(Product accessories)
        {
            products.Add(accessories);
        }

        public void RemoveProduct(Product product)
        {
            var existingProduct = products.FirstOrDefault(p => p.ProductID == product.ProductID);
            if (existingProduct != null)
            {
                products.Remove(existingProduct);
            }
        }

        

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public async Task<List<Product>> GetAllDevices()
        {
            return await Task.FromResult(products.Where(p => p.ProductType == ProductType.Device).ToList());
        }

        public async Task<List<Product>> GetAllAccessories()
        {
            return await Task.FromResult(products.Where(p => p.ProductType == ProductType.Accessories).ToList());
        }

        public void UpdateDevice(Product device)
        {
            var existingProduct = products.FirstOrDefault(p => p.ProductID == device.ProductID);
            if (existingProduct != null)
            {
                existingProduct = device;  // Update the product with new details
            }
        }

        public void UpdateAccessories(Product accessories)
        {
            var existingProduct = products.FirstOrDefault(p => p.ProductID == accessories.ProductID);
            if (existingProduct != null)
            {
                existingProduct = accessories;  // Update the product with new details
            }
        }


        

        public DataRow GetDeviceById(int productID)
        {
            var product = products.FirstOrDefault(p => p.ProductID == productID && p.ProductType == ProductType.Device);
            return product != null ? ToDataRow(product) : null;
        }

        public DataRow GetAccessoriesById(int productID)
        {
            var product = products.FirstOrDefault(p => p.ProductID == productID && p.ProductType == ProductType.Accessories);
            return product != null ? ToDataRow(product) : null;
        }

        public int GetProductID(string productName)
        {
            var product = products.FirstOrDefault(p => p.ProductName == productName);
            return product != null ? product.ProductID : 0;
        }

        public Product GetProductDetailsByID(int productID)
        {
            
            return products.FirstOrDefault(p => p.ProductID == productID);
        }




        public List<Product> GetPurchasedProducts()
        {
            return purchasedProducts;
        }



        public List<Product> GetRatedProducts()
        {
            return ratedProducts;
        }

        

        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredDevices(
            string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage)
        {
            var filteredProducts = products.Where(p => p.ProductType == ProductType.Device).ToList();

            // Apply search query and price filters
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                filteredProducts = filteredProducts.Where(p => p.ProductName.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.Price >= minPrice).ToList();
            }
            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.Price <= maxPrice).ToList();
            }

            // Apply sorting
            if (sortOrder == "asc")
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
            }
            else if (sortOrder == "desc")
            {
                filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
            }

            // Pagination
            var paginatedProducts = filteredProducts.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
            return await Task.FromResult((paginatedProducts, filteredProducts.Count));
        }

        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredAccessories(
            string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage)
        {
            var filteredProducts = products.Where(p => p.ProductType == ProductType.Accessories).ToList();

            // Apply search query and price filters
            if (!string.IsNullOrWhiteSpace(searchQuery))
            {
                filteredProducts = filteredProducts.Where(p => p.ProductName.Contains(searchQuery, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            if (minPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.Price >= minPrice).ToList();
            }
            if (maxPrice.HasValue)
            {
                filteredProducts = filteredProducts.Where(p => p.Price <= maxPrice).ToList();
            }

            // Apply sorting
            if (sortOrder == "asc")
            {
                filteredProducts = filteredProducts.OrderBy(p => p.Price).ToList();
            }
            else if (sortOrder == "desc")
            {
                filteredProducts = filteredProducts.OrderByDescending(p => p.Price).ToList();
            }

            // Pagination
            var paginatedProducts = filteredProducts.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
            return await Task.FromResult((paginatedProducts, filteredProducts.Count));
        }

        private DataRow ToDataRow(Product product)
        {
            var table = new DataTable();
            table.Columns.Add("ProductID", typeof(int));
            table.Columns.Add("ProductName", typeof(string));
            table.Columns.Add("Price", typeof(decimal));
            table.Columns.Add("StockAmount", typeof(int));

            var row = table.NewRow();
            row["ProductID"] = product.ProductID;
            row["ProductName"] = product.ProductName;
            row["Price"] = product.Price;
            row["StockAmount"] = product.StockAmount;
            table.Rows.Add(row);

            return row;
        }


    }
}
