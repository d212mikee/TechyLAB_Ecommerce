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
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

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
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person user = new Person(userID);
            return orderData.GetOrderByUserID(user);

        }

        public int GetActiveOrderID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            return orderData.GetActiveOrderID(userID);
        }

        public void OrderCheckout(int orderID, DateTime orderDate, decimal totalPrice)
        {
            if (orderID <= 0)
                throw new ArgumentException("Invalid order ID.");
            if (totalPrice <= 0)
                throw new ArgumentException("Total price must be greater than zero.");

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
            if (orderID <= 0)
                throw new ArgumentException("Invalid order ID.");

            return orderData.GetOrderDetailsById(orderID);

        }

        public void DispatchOrder(int orderID)
        {
            if (orderID <= 0)
                throw new ArgumentException("Invalid order ID.");

            StatusEnum status = StatusEnum.OnDelivery;
            Order order = new Order(orderID, status);
            orderData.DispatchOrder(order);
        }

        public List<Order> GetDispatchedOrders()
        {
            var orders = orderData.GetDispatchedOrders();
            if (orders == null || !orders.Any())
                throw new Exception("No dispatched orders found.");

            return orders;
        }

        public void FinishOrder(int orderID)
        {
            if (orderID <= 0)
                throw new ArgumentException("Invalid order ID.");

            StatusEnum status = StatusEnum.Finished;
            Order order = new Order(orderID, status);
            orderData.FinishOrder(order);
        }

        public List<Order> GetOrderHistory()
        {
            var orders = orderData.GetOrderHistory();
            if (orders == null || !orders.Any())
                throw new Exception("No order history found.");

            return orders;
        }
        
        public List<OrderList> GetOrderHistoryByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID);
            return orderData.GetOrderHistoryByUserID(person);
        }

       

        public void RemoveFromCart(int orderID, int productID)
        {
            if (orderID <= 0)
                throw new ArgumentException("Invalid order ID.");
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            orderData.RemoveFromCart(orderID, productID);
        }

        public List<OrderList> GetProcessedOrdersByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            return orderData.GetProcessedOrdersByUserID(userID);
        }

        public List<OrderList> GetDeliveryOrdersByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            return orderData.GetDeliveryOrdersByUserID(userID);
        }

        public List<OrderList> GetFinishedOrdersByUserID(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");


            return orderData.GetFinishedOrdersByUserID(userID);
        }

        public decimal ApplyDiscount(decimal totalPrice, decimal discountThreshold, decimal discountPercentage)
        {
            if (totalPrice > discountThreshold)
            {
                return totalPrice - (totalPrice * discountPercentage); // Apply discount
            }
            return totalPrice;
        }

        public async Task<List<Product>> ApplyAutomaticDiscountOnWeb(int orderID, IDiscountType discountType, decimal totalPrice)
        {
            var orderProducts = await orderData.GetProductsByOrderID(orderID);
            if (orderProducts == null)
            {
                throw new Exception("No products found in the order.");
            }

            if (totalPrice >= 2000m)
            {
                foreach (var product in orderProducts)
                {
                    var discountedPrice = discountType.ApplyDiscount(product); // Assuming ApplyDiscount applies the discount logic

                    product.Price = discountedPrice; // Update the product price with the discounted price
                }

            }
            return orderProducts;
        }

        public void AddWishlist(int userID, int productID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");
            if (productID <= 0)
                throw new ArgumentException("Invalid product ID.");

            Wishlist wishlist = new Wishlist(productID, userID);
            orderData.AddWishlist(wishlist);
        }

        public void RemoveWishlist(int wishlistID, int userID)
        {
            if (wishlistID <= 0)
                throw new ArgumentException("Invalid wishlist ID.");
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            orderData.RemoveWishlist(wishlistID, userID);
        }

        public List<WishList> GetWishListByUserID(int userID, bool isAuthenticated)
        {
            if (!isAuthenticated)
            {
                throw new ArgumentException("User must be signed in to view shopping cart");
            }

            return orderData.GetWishlistByUserID(userID);

        }


    }
}
