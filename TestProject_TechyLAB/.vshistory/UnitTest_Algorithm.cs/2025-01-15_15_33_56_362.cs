using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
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

        public List<Product> GetPurchasedProducts()
        {
            // Return mock data (example products)
            return new List<Product>
            {
                new Product(1, "Product A", 100, "imageA.jpg"),
                new Product(2, "Product B", 200, "imageB.jpg"),
                new Product(3, "Product C", 150, "imageC.jpg")
            };
        }

        [TestInitialize]
        public void Initialize()
        {
            
            storeData = new TestStore();
            orderData = new TestOrder();
            algorithmManagement = new AlgorithmManagement(orderData, storeData);
        }

        [TestMethod]
        public void GetPurchasedProducts_ShouldReturnListOfProducts_WhenProductsExist()
        {

            // Act
            var result = algorithmManagement.GetPurchasedProducts();

            // Assert
            Assert.IsNotNull(result, "The returned product list should not be null.");
            Assert.IsTrue(result.Count > 0, "The returned product list should contain products.");
        }




    }
}
