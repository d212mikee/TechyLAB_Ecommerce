using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer;

namespace DataAccess.TestRepo
{
    public class TestOrder : IOrderData
    {
        private List<Order> orders;
        private List<OrderList> orderLists;
        private List<OrderItem> orderItems;
        private int nextOrderID;
        private int nextOrderItemID;

        public TestOrder() 
        {
            orders = new List<Order>();
            orderLists = new List<OrderList>();
            orderItems = new List<OrderItem>();
            nextOrderID = 1;
            nextOrderItemID = 1;

            // Predefined test data
            orders.Add(new Order(nextOrderID++, 101, DateTime.Now, StatusEnum.Progress, 100.00m));
            orders.Add(new Order(nextOrderID++, 102, DateTime.Now, StatusEnum.Processed, 150.00m));
            orderItems.Add(new OrderItem(1, 201));
            orderItems.Add(new OrderItem(2, 202));
            orderLists.Add(new OrderList { orderID = 1, productID = 201, productName = "Product1", price = 50.00m });
            orderLists.Add(new OrderList { orderID = 2, productID = 202, productName = "Product2", price = 75.00m });
        }

        public void AddToCart(Order order, int productID)
        {
            orderItems.Add(new OrderItem(order.OrderID, productID));
        }

        public List<OrderList> GetOrderByUserID(Person user)
        {
            return orderLists.Where(o => o.userID == user.UserID).ToList();
        }

        public int GetActiveOrderID(int userID)
        {
            var order = orders.FirstOrDefault(o => o.UserID == userID && o.Status == StatusEnum.Progress);
            return order?.OrderID ?? 0;
        }

        public void OrderCheckout(Order order)
        {
            // Find the order in the fake list and update it
            var existingOrder = orders.FirstOrDefault(o => o.OrderID == order.OrderID);
            if (existingOrder != null)
            {
                existingOrder.OrderDate = order.OrderDate;
                existingOrder.TotalPrice = order.TotalPrice;
                existingOrder.Status = StatusEnum.Processed.ToString();
            }
            else
            {
                throw new Exception("Order not found");
            }
        }

    }
}
