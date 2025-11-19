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

        public List<Product> RecommendProductsByUserHistory(int userID) //related products recomendations by similar name
        {
            var orderHistory = GetOrderHistoryByUserID(userID);

            var purchasedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var order in orderHistory)
            {
                purchasedProductIDs.Add(order.productID);  

                var products = GetProductsWithSimilarName(order.productName);

                foreach (var product in products)
                {
                    
                    if (!purchasedProductIDs.Contains(product.ProductID) && !recommendedProductIDs.Contains(product.ProductID))
                    {
                        similarProducts.Add(product);
                        recommendedProductIDs.Add(product.ProductID); 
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

        public List<Product> GetProductsWithSimilarName(string productName)
        {
            var inputWords = productName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(1).ToArray();

            var allProducts = storeData.GetAllProducts();
            var similarProducts = new List<Product>();

            foreach (var product in allProducts)
            {
                
                var productWords = product.ProductName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(1).ToArray();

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

        public List<Product> RecommendProductsByUserWishlist(int userID) //related products recomendations by price
        {
            var userWishlist = GetWishlistByUserID(userID);

            var wishlistedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var item in userWishlist)
            {
                wishlistedProductIDs.Add(item.productID);  

                var products = GetProductsWithSimilarPrice(item.price);
                

                foreach (var product in products)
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

            var countt = similarProducts.Count;
            return similarProducts;
        }

        

        public List<Product> GetProductsWithSimilarPrice(decimal price)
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


        public async Task<List<Product>> RecommendProductsByUserWishlistByCPU(int userID)
        {
            var userWishlist = GetWishlistByUserID(userID);

            var wishlistedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var item in userWishlist)
            {
                wishlistedProductIDs.Add(item.productID);
            }
            var count = wishlistedProductIDs.Count;

            foreach (var item in userWishlist)
            {
                var similarCPUProducts = await GetProductsWithSimilarCPU(item.CPU);

                foreach (var product in similarCPUProducts)
                {
                    
                    if (!wishlistedProductIDs.Contains(product.ProductID))
                    {
                        similarProducts.Add(product);
                        recommendedProductIDs.Add(product.ProductID); // Mark as recommended

                        
                    }

                }
            }
            var countt = similarProducts.Count;
            
            return similarProducts.Take(4).ToList();
        }

        public async Task<List<Product>> GetProductsWithSimilarCPU(string CPU)
        {
            var allDevices = await storeData.GetAllDevices();
            var similarProducts = new List<Product>();

            
            if (string.IsNullOrEmpty(CPU))
            {
                return similarProducts;
            }

            var similarCPUs = await storeData.GetEquivalentCPU(CPU);

            // Find products with similar CPUs or the exact CPU
            similarProducts = allDevices.OfType<Device>().Where(device => similarCPUs.Contains(device.Cpu)).Cast<Product>()
            .ToList();
            var count = similarProducts.Count;
            return similarProducts;
        }

        public async Task<List<Product>> RecommendProductsByUserWishlistByGPU(int userID)
        {
            var userWishlist = GetWishlistByUserID(userID);

            var wishlistedProductIDs = new HashSet<int>();
            var recommendedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var item in userWishlist)
            {
                wishlistedProductIDs.Add(item.productID);
            }
            var count = wishlistedProductIDs.Count;

            foreach (var item in userWishlist)
            {
                var similarGPUProducts = await GetProductsWithSimilarGPU(item.GPU);

                foreach (var product in similarGPUProducts)
                {

                    if (!wishlistedProductIDs.Contains(product.ProductID))
                    {
                        similarProducts.Add(product);
                        recommendedProductIDs.Add(product.ProductID); // Mark as recommended


                    }

                }
            }
            var countt = similarProducts.Count;

            return similarProducts.Take(4).ToList();
        }

        public async Task<List<Product>> GetProductsWithSimilarGPU(string GPU)
        {
            var allDevices = await storeData.GetAllDevices();
            var similarProducts = new List<Product>();


            if (string.IsNullOrEmpty(GPU))
            {
                return similarProducts;
            }

            var similarGPUs = await storeData.GetEquivalentGPU(GPU);

            // Find products with similar CPUs or the exact CPU
            similarProducts = allDevices.OfType<Device>().Where(device => similarGPUs.Contains(device.Gpu)).Cast<Product>()
            .ToList();
            var count = similarProducts.Count;
            return similarProducts;
        }





    }
}
