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
            storeData = new TestStore();
            algorithmManagement = new AlgorithmManagement(orderData, storeData);
        }

        [TestMethod]
        public void RecommendProductsByUserHistory_ShouldReturnRecommendedProducts_WhenUserHasOrderHistory()
        {
            // Arrange
            int userID = 1;

            // Act
            var recommendedProducts = algorithmManagement.RecommendProductsByUserHistory(userID);

            // Assert
            Assert.IsNotNull(recommendedProducts, "Recommended products should not be null.");
            Assert.IsTrue(recommendedProducts.Count > 0, "Recommended products should contain at least one product.");
        }




    }
}
