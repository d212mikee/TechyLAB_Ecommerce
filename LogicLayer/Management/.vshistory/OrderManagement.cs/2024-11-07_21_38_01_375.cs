using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.Objects;
using DomainLayer.Interfaces;

namespace LogicLayer.Management
{
    public class OrderManagement : IOrderManagement
    {
        private readonly IOrderData orderData;

        public OrderManagement(IOrderData orderData)
        {
            this.orderData = orderData;
        }

        public void AddToCart(int userID, StatusEnum status, int productID)
        {
             status = StatusEnum.Progress.ToString();

            Order order = new Order(userID, status);
            OrderItem orderItem = new OrderItem(productID);

            orderData.AddToCart(order, orderItem);


        }
    }
}
