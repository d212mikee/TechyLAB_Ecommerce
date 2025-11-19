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
        private List<OrderItem> orderItem;
        private StatusEnum status;

        public Order(int orderID, int userID, DateTime orderDate, StatusEnum status)
        {
            this.orderID = orderID;
            this.userID = userID;
            this.orderDate = orderDate;
            this.status = status;
            orderItem = new List<OrderItem>();
        }


    }
}
