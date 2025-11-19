using DomainLayer.ClassModels;
using DomainLayer;
using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LogicLayer;
using LogicLayer.ManagementInterfaces;

namespace LogicLayer.Management
{
    public class AlgorithmManagement : IAlgorithmManagement
    {
        private readonly IOrderData orderData;
        private readonly IStoreData storeData;

        public AlgorithmManagement(IOrderData orderData, IStoreData storeData)
        {
            this.orderData = orderData;
            this.storeData = storeData;
        }

        public List<OrderList> GetOrderHistoryByUserID(int userID)
        {
            Person person = new Person(userID);
            return orderData.GetOrderHistoryByUserID(person);
        }

        public List<WishList> GetWishlistByUserID(int userID)
        {
            return orderData.GetWishlistByUserID(userID);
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

        public List<Product> RecommendProductsByUserWishlist(int userID) //related products recomendations
        {
            var userWishlist = GetWishlistByUserID(userID);

            var wishlistedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var item in userWishlist)
            {
                wishlistedProductIDs.Add(item.productID);  //store purchased productIDS

                var products = GetProductsWithSimilarPrice(item.price);
                

                foreach (var product in products)
                {
                    // Check if the product has not been purchased and not already recommended
                    if (!wishlistedProductIDs.Contains(product.ProductID) && !recommendedProductIDs.Contains(product.ProductID))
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

        public async Task<List<Product>> RecommendProductsByUserWishlistByCPU(int userID)
        {
            var userWishlist = GetWishlistByUserID(userID);

            var wishlistedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var item in userWishlist)
            {
                wishlistedProductIDs.Add(item.productID);

                var similarCPUProducts = await GetProductsWithSimilarCPU(item.CPU);

                foreach (var product in similarCPUProducts)
                {

                    if (!wishlistedProductIDs.Contains(product.ProductID) && !recommendedProductIDs.Contains(product.ProductID))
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

            return similarProducts;
        }

        private List<Product> GetProductsWithSimilarPrice(decimal price)
        {
            
            var allProducts = storeData.GetAllProducts();
            var similarProducts = new List<Product>();

            decimal lowerBound = price * 0.95m;
            decimal upperBound = price * 1.05m;

            foreach (var product in allProducts)
            {
                if (product.Price >= lowerBound && product.Price <= upperBound)
                {
                    similarProducts.Add(product);
                }

            }

            var countt = similarProducts.Count;

            return similarProducts;
        }

        private async Task<List<Product>> GetProductsWithSimilarCPU(string CPU)
        {
            var allDevices = await storeData.GetAllDevices();
            var similarProducts = new List<Product>();

            // Ensure that we don't process null or empty CPU values
            if (string.IsNullOrEmpty(CPU))
            {
                return similarProducts; // Return an empty list if CPU is invalid
            }

            // Check for CPU equivalence in the dictionary
            if (CPUEquivalents.TryGetValue(CPU, out var similarCPUs))
            {
                // Recommend devices with CPUs from the equivalents list or exact match
                similarProducts = allDevices.OfType<Device>() // Filter only Device objects
                    .Where(device => similarCPUs.Contains(device.Cpu) || device.Cpu == CPU)
                    .Cast<Product>()
                    .ToList();
            }
            else
            {
                // Recommend devices only with the exact CPU if no mapping exists
                similarProducts = allDevices.OfType<Device>()
                    .Where(device => device.Cpu == CPU)
                    .Cast<Product>()
                    .ToList();
            }

            // If no similar products are found based on CPU, you could optionally check GPU here if needed:
            if (similarProducts.Count == 0)
            {
                similarProducts = allDevices.OfType<Device>()
                    .Where(device => device.Gpu == CPU)  // Assuming a fallback to GPU comparison if CPU isn't found
                    .Cast<Product>()
                    .ToList();
            }

            var count = similarProducts.Count;
            return similarProducts;
        }


        private static readonly Dictionary<string, List<string>> CPUEquivalents = new Dictionary<string, List<string>>
        {
            { "A15 Bionic", new List<string> { "Snapdragon 8 Gen 1", "Exynos 2200", "Dimensity 9000" } },
            { "Snapdragon 8 Gen 1", new List<string> { "A15 Bionic", "Exynos 2200", "Dimensity 9000" } },
            { "Dual-core 1.2 GHz", new List<string> { "A15 Bionic", "Exynos 2200", "Dimensity 9000" } },

        };
    }
}
