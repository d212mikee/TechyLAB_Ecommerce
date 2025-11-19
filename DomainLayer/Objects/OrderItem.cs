using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Objects
{
    public class OrderItem
    {
        private int orderItemID;
        private int orderID;
        private int productID;

        public OrderItem(int productID)
        {
            this.productID = productID;
        }
        public OrderItem(int orderID, int productID)
        {
            this.orderID = orderID;
            this.productID = productID;
        }

        public OrderItem(int orderItemID, int orderID, int productID)
        {
            this.orderItemID = orderItemID;
            this.orderID = orderID;
            this.productID = productID;
        }

        public int OrderItemID 
        { get { return orderItemID; } }
        public int ProductID 
        { get {  return productID; } }
        public int OrderID
        { get { return orderID; } }
    }
}
