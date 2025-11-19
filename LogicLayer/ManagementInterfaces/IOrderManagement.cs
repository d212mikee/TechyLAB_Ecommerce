using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.ManagementInterfaces
{
    public interface IOrderManagement
    {
        void AddToCart(int userID, int productID);
        List<OrderList> GetOrderByUserID(int userID, bool isAuthenticated);
        int GetActiveOrderID(int userID);
        void OrderCheckout(int orderID, DateTime orderDate, decimal totalPrice);
        List<Order> GetProccessedOrders();
        DataTable GetOrderDetailsById(int orderID);
        void DispatchOrder(int orderID);
        List<Order> GetDispatchedOrders();
        void FinishOrder(int orderID);
        List<Order> GetOrderHistory();

        void RemoveFromCart(int orderID, int productID);
        List<OrderList> GetProcessedOrdersByUserID(int userID);
        List<OrderList> GetDeliveryOrdersByUserID(int userID);
        List<OrderList> GetFinishedOrdersByUserID(int userID);
        decimal ApplyDiscount(decimal totalPrice, decimal discountThreshold, decimal discountPercentage);
        void AddWishlist(int userID, int productID);
        void RemoveWishlist(int wishlistID, int userID);
        List<WishList> GetWishListByUserID(int userID, bool isAuthenticated);
        Task<List<Product>> ApplyAutomaticDiscountOnWeb(int orderID, IDiscountType discountType, decimal totalPrice);
    }
        
}
