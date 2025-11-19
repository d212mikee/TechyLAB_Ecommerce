using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer;
using Moq;

namespace DataAccess.TestRepo
{
    public class TestOrder
    {
        public Mock<IOrderData> GetMockOrderData()
        {
            var mock = new Mock<IOrderData>();

            //AddToCart
            mock.Setup(m => m.AddToCart(It.IsAny<Order>(), It.IsAny<int>()))
            .Verifiable();

            //GetOrderByUserID
            mock.Setup(m => m.GetOrderByUserID(It.IsAny<Person>()))
                .Returns(new List<OrderList>
                {
                new OrderList { userID = 1, orderID = 1, productID = 101, productName = "Sample Product", price = 10.00m },
                new OrderList { userID = 1, orderID = 1, productID = 102, productName = "Another Product", price = 20.00m }
                });

            //  GetActiveOrderID
            mock.Setup(m => m.GetActiveOrderID(It.IsAny<int>()))
                .Returns(1);

            //  OrderCheckout
            mock.Setup(m => m.OrderCheckout(It.IsAny<Order>()))
                .Verifiable();

            //  GetProccessedOrders
            mock.Setup(m => m.GetProccessedOrders())
                .Returns(new List<Order>
                {
                    new Order(1, 1, DateTime.Now, 100.00m, StatusEnum.Processed)
                });

            // GetOrderDetailsById
            mock.Setup(m => m.GetOrderDetailsById(It.IsAny<int>()))
                .Returns(new DataTable());

            // DispatchOrder
            mock.Setup(m => m.DispatchOrder(It.IsAny<Order>()))
                .Verifiable();

            // GetDispatchedOrders
            mock.Setup(m => m.GetDispatchedOrders())
                .Returns(new List<Order>
                {
                new Order(1, 1, DateTime.Now, 100.00m, StatusEnum.OnDelivery)
                });

            // FinishOrder
            mock.Setup(m => m.FinishOrder(It.IsAny<Order>()))
                .Verifiable();

            // GetOrderHistory
            mock.Setup(m => m.GetOrderHistory())
                .Returns(new List<Order>
                {
                new Order(1, 1, DateTime.Now, 100.00m, StatusEnum.Finished)
                });

            // GetOrderHistoryByUserID
            mock.Setup(m => m.GetOrderHistoryByUserID(It.IsAny<Person>()))
                .Returns(new List<OrderList>
                {
                new OrderList { orderID = 1, productID = 101, productName = "Device", price = 10.00m }
                });

            mock.Setup(m => m.RemoveFromCart(It.IsAny<int>(), It.IsAny<int>()))
            .Verifiable();

            // GetProcessedOrdersByUserID
            mock.Setup(m => m.GetProcessedOrdersByUserID(It.IsAny<int>()))
                .Returns(new List<OrderList>
                {
                new OrderList { orderID = 1, userID = 1, totalPrice = 100.00m, productID = 101, productName = "Sample Product", price = 10.00m, OrderDate = DateTime.Now, status = StatusEnum.Processed }
                });

            // GetDeliveryOrdersByUserID
            mock.Setup(m => m.GetDeliveryOrdersByUserID(It.IsAny<int>()))
                .Returns(new List<OrderList>
                {
                new OrderList { orderID = 1, userID = 1, totalPrice = 100.00m, productID = 101, productName = "Sample Product", price = 10.00m, OrderDate = DateTime.Now, status = StatusEnum.OnDelivery }
                });

            // GetFinishedOrdersByUserID
            mock.Setup(m => m.GetFinishedOrdersByUserID(It.IsAny<int>()))
                .Returns(new List<OrderList>
                {
                new OrderList { orderID = 1, userID = 1, totalPrice = 100.00m, productID = 101, productName = "Sample Product", price = 10.00m, OrderDate = DateTime.Now, status = StatusEnum.Finished }
                });

            // AddWishlist
            mock.Setup(m => m.AddWishlist(It.IsAny<Wishlist>()))
                .Verifiable();

            // RemoveWishlist
            mock.Setup(m => m.RemoveWishlist(It.IsAny<int>(), It.IsAny<int>()))
                .Verifiable();

            // GetWishlistByUserID
            mock.Setup(m => m.GetWishlistByUserID(It.IsAny<int>()))
                .Returns(new List<WishList>
                {
                new WishList { wishlistID = 1, userID = 1, productID = 101, productName = "Sample Product", price = 1000.00m, CPU = "I7", GPU = "RTX 4050" }
                });




            return mock;
        }
    }
}
