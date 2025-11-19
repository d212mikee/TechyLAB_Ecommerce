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

        public List<Product> GetAllProducts()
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

        public List<Product> RecommendTopPurchasedProducts(int productID)
        {
            List<Product> allProducts = GetPurchasedProducts(); 

            var productCountMap = new Dictionary<int, int>(); 

            foreach (var product in allProducts)
            {
                if (productCountMap.TryGetValue(product.ProductID, out int count)) //count how many times product was bought
                {
                    productCountMap[product.ProductID] = count + 1;
                }
                else
                {
                    productCountMap[product.ProductID] = 1;
                }
            }

            // Sort by count and get top  product IDs
            var topProductIDs = productCountMap.OrderByDescending(keyValue => keyValue.Value).Take(4).Select(keyValue => keyValue.Key);

            var recommendedProducts = new List<Product>();
            foreach (int productId in topProductIDs)
            {
                var product = storeData.GetProductDetailsByID(productId); 
                if (product != null)
                {
                    recommendedProducts.Add(product);
                }
            }

            return recommendedProducts;

        }


        public List<OrderList> GetOrderHistoryByUserID(int userID)
        {
            Person person = new Person(userID);
            return orderData.GetOrderHistoryByUserID(person);
        }

        public List<Product> RecommendProductsByUserHistory(int userID) //related products recomendations
        {
            var orderHistory = GetOrderHistoryByUserID(userID);
            
  
            var purchasedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>(); 
            var similarProducts = new List<Product>();

            foreach (var order in orderHistory)
            {
                purchasedProductIDs.Add(order.productID);  //store purchased productIDS

                var products = GetProductsWithSimilarName(order.productName); 

                foreach (var product in products)
                {
                    // Check if the product has not been purchased and not already recommended
                    if (!purchasedProductIDs.Contains(product.ProductID) && !recommendedProductIDs.Contains(product.ProductID))
                    {
                        similarProducts.Add(product);
                        recommendedProductIDs.Add(product.ProductID); // Mark as recommended
                        if (similarProducts.Count >= 4)
                        {
                            return similarProducts;
                        }
                    }
                }
            }

            var countt = similarProducts.Count;
            return similarProducts;
        }

        private List<Product> GetProductsWithSimilarName(string productName)
        {
            var inputWords = productName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(3).ToArray();

            var allProducts = storeData.GetAllProducts();
            var similarProducts = new List<Product>();

            foreach (var product in allProducts)
            {
                // Split the current product's name into words and take the first five words
                var productWords = product.ProductName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(3).ToArray();

                // Compare the words
                if (productWords.SequenceEqual(inputWords) && !product.ProductName.Equals(productName, StringComparison.OrdinalIgnoreCase))
                {
                    similarProducts.Add(product);
                }

            }

            
            var countt = similarProducts.Count;
            
            return similarProducts;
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

        public decimal ApplyDiscount(decimal totalPrice, decimal discountThreshold, decimal discountPercentage)
        {
            if (totalPrice > discountThreshold)
            {
                return totalPrice - (totalPrice * discountPercentage); // Apply discount
            }
            return totalPrice;
        }

    }
}
