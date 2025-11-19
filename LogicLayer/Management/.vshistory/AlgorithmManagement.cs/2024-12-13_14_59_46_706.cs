using DomainLayer.ClassModels;
using DomainLayer;
using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class AlgorithmManagement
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
    }
}
