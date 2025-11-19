using DomainLayer.ClassModels;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Interfaces
{
    public interface IOrderData
    {
        void AddToCart(Order order, int productID);
        List<OrderList> GetOrderByUserID(Person user);
        int GetActiveOrderID(int userID);
        void OrderCheckout(Order order);
        List<Order> GetProccessedOrders();
        DataTable GetOrderDetailsById(int orderID);
        void DispatchOrder(Order order);
        List<Order> GetDispatchedOrders();
        void FinishOrder(Order order);
        List<Order> GetOrderHistory();
        List<OrderList> GetOrderHistoryByUserID(Person user);
        void RemoveFromCart(int orderID, int productID);
        List<OrderList> GetProcessedOrdersByUserID(int userID);
        List<OrderList> GetDeliveryOrdersByUserID(int userID);
        List<OrderList> GetFinishedOrdersByUserID(int userID);
        void AddWishlist(Wishlist wishlist);
        void RemoveWishlist(int wishlistID, int userID);
        List<WishList> GetWishlistByUserID(int userID);
        Task<List<Product>> GetProductsByOrderID(int orderID);


    }
}
