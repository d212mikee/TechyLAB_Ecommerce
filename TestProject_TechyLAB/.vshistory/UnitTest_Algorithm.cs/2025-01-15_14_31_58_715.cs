using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess.Respositories;
using DataAccess.TestRepo;
using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;

namespace TestProject_TechyLAB
{
    [TestClass]
    public class UnitTest_Algorithm
    {
        private AlgorithmManagement algorithmManagement;
        private IOrderData orderData;
        private IStoreData storeData;

        [TestInitialize]
        public void Initialize()
        {
            
            algorithmManagement = new AlgorithmManagement(orderData, storeData);
        }

        [TestMethod]
        public void GetOrderHistoryByUserID_ShouldReturnOrders_WhenValidUserID()
        {
            // Arrange
            int userID = 1;

            // Act
            var orderHistory = algorithmManagement.GetOrderHistoryByUserID(userID);

            // Assert
            Assert.IsNotNull(orderHistory, "Order history should not be null.");
            Assert.IsTrue(orderHistory.Count > 0, "Order history should contain orders.");
        }

        [TestMethod]
        public void GetOrderHistoryByUserID_ShouldReturnEmptyList_WhenNoOrdersForUser()
        {
            // Arrange
            int userID = 999; // A user with no orders

            // Act
            var orderHistory = algorithmManagement.GetOrderHistoryByUserID(userID);

            // Assert
            Assert.IsNotNull(orderHistory, "Order history should not be null.");
            Assert.AreEqual(0, orderHistory.Count, "Order history should be empty.");
        }




    }
}
