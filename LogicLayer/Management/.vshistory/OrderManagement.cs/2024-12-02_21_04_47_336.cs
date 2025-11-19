using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.Objects;
using DomainLayer.Interfaces;
using DomainLayer.ClassModels;
using System.Data;

namespace LogicLayer.Management
{
    public class OrderManagement : IOrderManagement
    {
        private readonly IOrderData orderData;
        private readonly IStoreData storeData;

        public OrderManagement(IOrderData orderData, IStoreData storeData)
        {
            this.orderData = orderData;
            this.storeData = storeData;
        }

        public void AddToCart(int userID, int productID)
        {
            StatusEnum status = StatusEnum.Progress;

            Order order = new Order(userID, status);

            orderData.AddToCart(order, productID);
        }

        public List<OrderList> GetOrderByUserID(int userID, bool isAuthenticated)
        {
            if (!isAuthenticated)
            {
                throw new ArgumentException("User must be signed in to view shopping cart");
            }

            Person user = new Person(userID);
            return orderData.GetOrderByUserID(user);
        }

        public int GetActiveOrderID(int userID)
        {
            return orderData.GetActiveOrderID(userID);
        }

        public void OrderCheckout(int orderID, DateTime orderDate, decimal totalPrice)
        {
            orderDate = DateTime.Now;
       
            Order order = new Order(orderID, orderDate, totalPrice);
            orderData.OrderCheckout(order);

        }

        public List<Order> GetProccessedOrders()
        {
            return orderData.GetProccessedOrders();
        }

        public DataTable GetOrderDetailsById(int orderID)
        {
            return orderData.GetOrderDetailsById(orderID);

        }

        public void DispatchOrder(int orderID)
        {
            StatusEnum status = StatusEnum.OnDelivery;
            Order order = new Order(orderID, status);
            orderData.DispatchOrder(order);
        }

        public List<Order> GetDispatchedOrders()
        {
            return orderData.GetDispatchedOrders();
        }

        public void FinishOrder(int orderID)
        {
            StatusEnum status = StatusEnum.Finished;
            Order order = new Order(orderID, status);
            orderData.FinishOrder(order);
        }

        public List<Order> GetOrderHistory()
        {
            return orderData.GetOrderHistory();
        }
        
        public List<OrderList> GetOrderHistoryByUserID(int userID)
        {
            Person person = new Person(userID);
            return orderData.GetOrderHistoryByUserID(person);
        }

        public List<Product> RecommendProductsByUserHistory(int userID)
        {
            // Fetch the user's order history
            var orderHistory = GetOrderHistoryByUserID(userID);

            // Create a set to track previously purchased product IDs
            var purchasedProductIDs = new HashSet<int>();
            var similarProducts = new List<Product>();

            foreach (var order in orderHistory)
            {
                purchasedProductIDs.Add(order.productID);

                // Find products with similar names
                var products = GetProductsWithSimilarName(order.productName);
                foreach (var product in products)
                {
                    // Avoid adding already purchased products
                    if (!purchasedProductIDs.Contains(product.ProductID))
                    {
                        similarProducts.Add(product);
                    }
                }
            }

            return similarProducts;
        }

        private List<Product> GetProductsWithSimilarName(string productName)
        {
            var allProducts = storeData.GetAllProducts();
            var similarProducts = new List<Product>();

            foreach (var product in allProducts)
            {
                if (product.ProductName.Contains(productName, StringComparison.OrdinalIgnoreCase))
                {
                    similarProducts.Add(product);
                }
            }

            return similarProducts;
        }



        //public List<Product> RecommendProductsByUserHistory(int userID)
        //{
        //    List<OrderList> orderHistory = GetOrderHistoryByUserID(userID);
        //    List<Product> allProducts = storeData.GetAllProducts();

        //    var purchasedProductIDs = orderHistory.Select(o => o.productID).ToHashSet();

        //    var recommendedProducts = allProducts
        //        .Where(product => !purchasedProductIDs.Contains(product.ProductID) && 
        //        orderHistory.Any(order =>product.ProductName.Contains(order.productName, StringComparison.OrdinalIgnoreCase) && // Find similar products not purchased by the user
        //        Math.Abs(product.Price - order.price) <= 10)).Distinct()
        //        .ToList();

        //    return recommendedProducts;
        //}

        public void RemoveFromCart(int orderID, int productID)
        {
            orderData.RemoveFromCart(orderID, productID);
        }

        public List<OrderList> GetProcessedOrdersByUserID(int userID)
        {
            return orderData.GetProcessedOrdersByUserID(userID);
        }

        public List<OrderList> GetDeliveryOrdersByUserID(int userID)
        {
            return orderData.GetDeliveryOrdersByUserID(userID);
        }

        public List<OrderList> GetFinishedOrdersByUserID(int userID)
        {
            return orderData.GetFinishedOrdersByUserID(userID);
        }



    }
}
