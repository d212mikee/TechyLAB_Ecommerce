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

        public Order(int userID, StatusEnum status) //adding to cart
        {
            this.userID = userID;
            this.status = status;
            orderItems = new List<OrderItem>();
        }

        

        public Order(int orderID, DateTime orderDate, decimal totalPrice) //for checkout
        {
            this.orderID = orderID;
            this.orderDate = orderDate;
            this.totalPrice = totalPrice;
        }

        public Order(int orderID, int userID, DateTime orderDate, decimal totalPrice, StatusEnum status)  //employee view for seeing paid orders
        {
            this.orderID = orderID;
            this.userID = userID;
            this.orderDate = orderDate;
            this.status = status;
            this.totalPrice = totalPrice;
        }



        public int OrderID 
        { get {  return orderID; } set { orderID = value; } }

        public int UserID
        { get { return userID; } set { userID = value; } }

        public DateTime OrderDate
        { get { return orderDate; } set { orderDate = value; } }

        public decimal TotalPrice
        { get { return totalPrice; } set { totalPrice = value; } }

        public StatusEnum Status
        { get { return status; } set { status = value; } }



    }
}
