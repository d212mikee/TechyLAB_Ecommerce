using DomainLayer.Objects;
using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer
{
    public class Order
    {
        private int orderID;
        private int nextOrderID;
        private int userID;
        private DateTime orderDate;
        //private StatusEnum status;
        private decimal totalPrice;
        private List<OrderItem> orderItems;
        private StatusEnum status;

        public Order(int orderID, int userID, DateTime orderDate, StatusEnum status, decimal totalPrice)
        {
            this.orderID = orderID;
            this.userID = userID;
            this.orderDate = orderDate;
            this.status = status;
            this.totalPrice = totalPrice;
            orderItems = new List<OrderItem>();
        }

        public int OrderID 
        { get {  return orderID; }}

        public int UserID
        { get { return userID; } }

        public DateTime OrderDate
        { get { return orderDate; }}

        public decimal TotalPrice
        { get { return totalPrice; }}

        public StatusEnum Status
        { get { return status; }}



    }
}
