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
            //OrderItem orderItem = new OrderItem(productID);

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
            List<OrderList> orderHistory = GetOrderHistoryByUserID(userID);

            List<Product> allProducts = productData.GetAllProducts(); // Assuming you have this method in your data layer

            var recommendedProducts = new List<Product>();

            foreach (var purchasedProduct in orderHistory)
            {
                var similarProducts = allProducts
                    .Where(p => p.ProductName.Contains(purchasedProduct.productName, StringComparison.OrdinalIgnoreCase)
                                && Math.Abs(p.Price - purchasedProduct.price) <= 10) // Price range, adjust as needed
                    .ToList();

                recommendedProducts.AddRange(similarProducts);
            }

            
            recommendedProducts = recommendedProducts.Distinct().ToList();

            return recommendedProducts;
        }

    }
}
