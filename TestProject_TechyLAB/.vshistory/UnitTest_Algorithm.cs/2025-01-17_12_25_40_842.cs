using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccess;
using DataAccess.Respositories;
using DataAccess.TestRepo;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;
using Moq;

namespace TestProject_TechyLAB
{
    [TestClass]
    public class UnitTest_Algorithm
    {
        private AlgorithmManagement algorithmManagement;

        private Mock<IStoreData> storeData;
        private Mock<IOrderData> orderData;


        [TestInitialize]
        public void Initialize()
        {

            //var testOrder = new DataAccess.TestRepo.TestOrder();
            //orderData = testOrder.GetMockOrderData().Object;
            orderData = new Mock<IOrderData>();
            storeData = new Mock<IStoreData>();
          

            algorithmManagement = new AlgorithmManagement(orderData.Object, storeData.Object);
        }

        [TestMethod]
        public void Test_GetOrderHistoryByUserID_Returns_Valid_OrderHistory()
        {
            // Arrange
            int userID = 1;

            
            var expectedOrderHistory = new List<OrderList>
            {
                new OrderList { orderID = 1, productID = 101, productName = "Device", price = 10.00m }
            };

            
            orderData.Setup(m => m.GetOrderHistoryByUserID(It.IsAny<Person>())).Returns(expectedOrderHistory);

            // Act
            var result = algorithmManagement.GetOrderHistoryByUserID(userID);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(expectedOrderHistory.Count, result.Count); // Ensures the count matches
            Assert.AreEqual(expectedOrderHistory[0].productID, result[0].productID); 
            Assert.AreEqual(expectedOrderHistory[0].productName, result[0].productName); 
        }

        [TestMethod]
        public void Test_RecommendProductsByUserHistory_Returns_Valid_Recommendations()
        {
            // Arrange
            int userID = 1;

            
            orderData.Setup(m => m.GetOrderHistoryByUserID(It.IsAny<Person>()))
                .Returns(new List<OrderList>
                {
                    new OrderList { orderID = 1, productID = 101, productName = "Device", price = 10.00m }
                });

            
            storeData.Setup(m => m.GetAllProducts()).Returns(new List<Product>
            {
                new Product ( 1,  "Device 1",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                    new Product ( 2,  "Device 2",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                    new Product ( 3,  "Ac 1",  "30cm",  100.00m,  ProductType.Accessories,  "null" ),
                    new Product ( 4,  "Ac 2",  "30cm",  1000.00m,  ProductType.Accessories,  "null" )
            });


            var result = algorithmManagement.RecommendProductsByUserHistory(userID);

            // Assert
            Assert.IsNotNull(result);
            Assert.AreEqual(2, result.Count); // Expecting 1 recommended product
            Assert.IsTrue(result.Exists(p => p.ProductID == 2)); // Checking if productID 2 is in the recommendations
        }

        [TestMethod]
        public void Test_RecommendProductsByUserHistory_Returns_Empty_On_No_OrderHistory()
        {
            // Arrange
            int userID = 1;

            
            orderData.Setup(m => m.GetOrderHistoryByUserID(It.IsAny<Person>()))
                .Returns(new List<OrderList>());


            storeData.Setup(m => m.GetAllProducts()).Returns(new List<Product>
            {
                    new Product ( 1,  "Device 1",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                    new Product ( 2,  "Device 2",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                    new Product ( 3,  "Ac 1",  "30cm",  100.00m,  ProductType.Accessories,  "null" ),
                    new Product ( 4,  "Ac 2",  "30cm",  1000.00m,  ProductType.Accessories,  "null" )
            });

            
            var result = algorithmManagement.RecommendProductsByUserHistory(userID);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); // No recommendations should be made
        }

        [TestMethod]
        public void Test_GetProductsWithSimilarName_Returns_Similar_Products()
        {
            // Arrange
            var productName = "Device"; 
            var expectedProducts = new List<Product>
            {
                new Product ( 1,  "Device 1",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                new Product ( 2,  "Device 2",  "30cm",  1000.00m,  ProductType.Device,  "null" )
            };

            
            storeData.Setup(m => m.GetAllProducts()).Returns(new List<Product>
            {
                new Product ( 1,  "Device 1",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                new Product ( 2,  "Device 2",  "30cm",  1000.00m,  ProductType.Device,  "null" ),
                new Product ( 3,  "Ac 1",  "30cm",  100.00m,  ProductType.Accessories,  "null" ),
                new Product ( 4,  "Ac 2",  "30cm",  1000.00m,  ProductType.Accessories,  "null" )
            });

            // Act
            var result = algorithmManagement.GetProductsWithSimilarName(productName);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(expectedProducts.Count, result.Count); // Ensure the count matches
            
        }

        [TestMethod]
        public void Test_GetProductsWithSimilarName_Returns_Empty_On_No_Matches()
        {
            // Arrange
            var productName = "NonExistentProduct"; 

            storeData.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "30cm", 1000.00m, ProductType.Device, "null"),
                    new Product(2, "Device 2", "30cm", 1000.00m, ProductType.Device, "null"),
                    new Product(3, "Ac 1", "30cm", 100.00m, ProductType.Accessories, "null"),
                    new Product(4, "Ac 2", "30cm", 1000.00m, ProductType.Accessories, "null")
                });

            // Act
            var result = algorithmManagement.GetProductsWithSimilarName(productName);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); 
        }

        [TestMethod]
        public void Test_GetProductsWithSimilarName_Returns_Empty_On_Empty_ProductList()
        {
            // Arrange
            var productName = "Device"; 
            storeData.Setup(m => m.GetAllProducts()).Returns(new List<Product>()); // No products in the database

            // Act
            var result = algorithmManagement.GetProductsWithSimilarName(productName);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); 
        }

        [TestMethod]
        public void Test_GetWishlistByUserID_Returns_Valid_Wishlist()
        {
            // Arrange
            int userID = 1;

            orderData.Setup(m => m.GetWishlistByUserID(It.IsAny<int>()))
                .Returns(new List<WishList>
                {
                    new WishList { wishlistID = 1, userID = 1, productID = 101, productName = "Device 3", price = 1000.00m, CPU = "I7", GPU = "RTX 4050" }
                });

            // Act
            var result = algorithmManagement.GetWishlistByUserID(userID);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(1, result.Count); 
            Assert.AreEqual("Device 3", result[0].productName); 
            Assert.AreEqual(101, result[0].productID); 
        }

        [TestMethod]
        public async Task Test_RecommendProductsByUserWishlistByCPU_Returns_Valid_Recommendations()
        {
            // Arrange
            int userID = 1;

            
            orderData.Setup(m => m.GetWishlistByUserID(It.IsAny<int>()))
                .Returns(new List<WishList>
                {
                    new WishList { wishlistID = 1, userID = 1, productID = 101, productName = "Device 3", price = 1000.00m, CPU = "I7", GPU = "RTX 4050" }
                });

            
            storeData.Setup(m => m.GetAllDevices())
            .ReturnsAsync(new List<Product>
            {
                new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" ),
                new Device ( 2,  "Device 2",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "R7", "RTX 4050" ),
                new Device ( 101,  "Device 3",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 4050" )
            });

         
            storeData.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "R7" });

            
            // Act
            var result = await algorithmManagement.RecommendProductsByUserWishlistByCPU(userID);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(1, result.Count); 
            
        }

        [TestMethod]
        public async Task Test_RecommendProductsByUserWishlistByCPU_Returns_Empty_On_No_Wishlist()
        {
            // Arrange
            int userID = 1;

            orderData.Setup(m => m.GetWishlistByUserID(It.IsAny<int>()))
                .Returns(new List<WishList>()); // No wishlist items for the user

            storeData.Setup(m => m.GetAllDevices())
                .ReturnsAsync(new List<Product>
                {
                    new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" ),
                    new Device ( 2,  "Device 2",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "R7", "RTX 4050" ),
                    new Device ( 101,  "Device 3",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 4050" )
                });

            storeData.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "R7" });

            // Act
            var result = await algorithmManagement.RecommendProductsByUserWishlistByCPU(userID);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); 
        }

        [TestMethod]
        public async Task Test_GetProductsWithSimilarCPU_Returns_Similar_Products()
        {
            // Arrange
            string CPU = "I7";

            // Mocking GetAllDevices to return a list of products
            storeData.Setup(m => m.GetAllDevices())
                .ReturnsAsync(new List<Product>
                {
                    new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" ),
                    new Device ( 2,  "Device 2",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "R7", "RTX 4050" ),
                    new Device ( 101,  "Device 3",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 4050" )
                });

            // Mocking GetEquivalentCPU to return a list of equivalent CPUs
            storeData.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "R7" });


            // Act
            var result = await algorithmManagement.GetProductsWithSimilarCPU(CPU);

            // Assert
            Assert.IsNotNull(result); // Ensure result is not null
            Assert.AreEqual(1, result.Count); 
            
        }

        [TestMethod]
        public async Task Test_GetProductsWithSimilarCPU_Returns_Empty_On_No_Products()
        {
            // Arrange
            string CPU = "I7";

            storeData.Setup(m => m.GetAllDevices())
                .ReturnsAsync(new List<Product>()); // No devices in the store

            storeData.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "R7" });

            // Act
            var result = await algorithmManagement.GetProductsWithSimilarCPU(CPU);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); 
        }

        [TestMethod]
        public async Task Test_GetProductsWithSimilarCPU_Returns_Empty_On_No_Equivalent_CPUs()
        {
            // Arrange
            string CPU = "I7";
            
            storeData.Setup(m => m.GetAllDevices())
                .ReturnsAsync(new List<Product>
                {
                    new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" ),
                    new Device ( 2,  "Device 2",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "R7", "RTX 4050" ),
                    new Device ( 101,  "Device 3",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 4050" )
                });

            storeData.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string>()); // No equivalent CPUs found

            // Act
            var result = await algorithmManagement.GetProductsWithSimilarCPU(CPU);

            // Assert
            Assert.IsNotNull(result); 
            Assert.AreEqual(0, result.Count); 
        }

        [TestMethod]
        public void Test_GetPurchasedProducts_Returns_Valid_Purchased_Products()
        {
            // Arrange
            var expectedPurchasedProducts = new List<Product>
            {
                new Product(1, "Device 1", "null"),
                new Product(2, "Device 2", "null")
            };

            storeData.Setup(m => m.GetPurchasedProducts()).Returns(expectedPurchasedProducts);

            
            // Act
            var purchasedProducts = algorithmManagement.GetPurchasedProducts();

            // Assert
            Assert.IsNotNull(purchasedProducts); 
            Assert.AreEqual(2, purchasedProducts.Count); // Verify the correct number of purchased products
            CollectionAssert.AreEqual(expectedPurchasedProducts, purchasedProducts); // Verify the exact products returned
        }

        [TestMethod]
        public void Test_RecommendTopPurchasedProducts_Returns_Top_Purchased_Products()
        {
            // Arrange
            var expectedTopProducts = new List<Product>
            {
                new Product(1, "Device 1", 100.00m, "null"),
                new Product(2,  "Device 2", 100.00m,  "null" ),
                new Product(3,  "Device 3", 100.00m,  "null" ),
                new Product(4,  "Device 4", 100.00m,  "null" )
            };

   
            storeData.Setup(m => m.GetPurchasedProducts())
                .Returns(new List<Product>
                {
                    new Product (  1,  "Device 1",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  1,  "Device 1",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  4,  "Device 4",  "null" ),
                    new Product (  4,  "Device 4",  "null" ),
                    new Product (  5,  "Device 5",  "null" ),
                    new Product (  6,  "Device 6",  "null" )
                });

            
            storeData.Setup(m => m.GetProductDetailsByID(It.IsAny<int>()))
                .Returns((int id) =>
                {
                    if (id == 1) return new Product(1, "Device 1", 100.00m, "null");
                    if (id == 2) return new Product(2, "Device 2", 100.00m, "null");
                    if (id == 3) return new Product(3, "Device 3", 100.00m, "null");
                    if (id == 4) return new Product(4, "Device 4", 100.00m, "null");
                    return null;
                });


            // Act
            var recommendedProducts = algorithmManagement.RecommendTopPurchasedProducts(1);

            // Assert
            Assert.IsNotNull(recommendedProducts); // Ensure the result is not null
            Assert.AreEqual(expectedTopProducts.Count, recommendedProducts.Count); 
            Assert.AreEqual(4, recommendedProducts.Count); 
        }

        [TestMethod]
        public void Test_RecommendTopPurchasedProducts_Returns_Empty_On_No_Purchases()
        {
            // Arrange
            storeData.Setup(m => m.GetPurchasedProducts())
                .Returns(new List<Product>()); // No purchased products

            // Act
            var recommendedProducts = algorithmManagement.RecommendTopPurchasedProducts(1);

            // Assert
            Assert.IsNotNull(recommendedProducts); 
            Assert.AreEqual(0, recommendedProducts.Count); 
        }

        [TestMethod]
        public void Test_RecommendTopPurchasedProducts_Handles_Null_ProductDetails()
        {
            // Arrange
            storeData.Setup(m => m.GetPurchasedProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "null"),
                    new Product(999, "Unknown Device", "null") // Invalid product ID
                });

            storeData.Setup(m => m.GetProductDetailsByID(It.IsAny<int>()))
                .Returns((int id) =>
                {
                    if (id == 1) return new Product(1, "Device 1", 100.00m, "null");
                    return null; 
                });

            // Act
            var recommendedProducts = algorithmManagement.RecommendTopPurchasedProducts(1);

            // Assert
            Assert.IsNotNull(recommendedProducts); 
            Assert.AreEqual(1, recommendedProducts.Count); 
        }


        [TestMethod]
        public void Test_GetProductsWithSimilarPrice_Returns_Valid_Similar_Price_Products()
        {
            // Arrange
            decimal targetPrice = 1000.00m;

            // Mocking GetAllProducts to return a list of products
            storeData.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "30cm", 1050.00m, ProductType.Device, "null"),   
                    new Product(2, "Device 2", "30cm", 1050.00m, ProductType.Device, "null"), 
                    new Product(3, "Ac 1", "30cm", 100.00m, ProductType.Accessories, "null"), 
                    new Product(4, "Ac 2", "30cm", 100.00m, ProductType.Accessories, "null") 
                });


            // Act
            var similarProducts = algorithmManagement.GetProductsWithSimilarPrice(targetPrice);

            // Assert
            Assert.IsNotNull(similarProducts); 
            Assert.AreEqual(2, similarProducts.Count); 
            Assert.IsTrue(similarProducts.Any(p => p.ProductID == 1)); 
            Assert.IsTrue(similarProducts.Any(p => p.ProductID == 2)); 
            Assert.IsFalse(similarProducts.Any(p => p.ProductID == 3)); // Ac 1 should not be in the result
            Assert.IsFalse(similarProducts.Any(p => p.ProductID == 4)); // Ac 2 should not be in the result
        }

        [TestMethod]
        public void Test_GetProductsWithSimilarPrice_Returns_Empty_On_No_Matching_Products()
        {
            // Arrange
            decimal targetPrice = 2000.00m; // No product in this range

            storeData.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(2, "Device 2", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(3, "Ac 1", "30cm", 100.00m, ProductType.Accessories, "null"),
                    new Product(4, "Ac 2", "30cm", 100.00m, ProductType.Accessories, "null")
                });

            // Act
            var similarProducts = algorithmManagement.GetProductsWithSimilarPrice(targetPrice);

            // Assert
            Assert.IsNotNull(similarProducts); 
            Assert.AreEqual(0, similarProducts.Count); 
        }


        [TestMethod]
        public void Test_RecommendProductsByUserWishlist_Returns_Valid_Recommendations()
        {
            // Arrange
            int userID = 1;

            
            orderData.Setup(m => m.GetWishlistByUserID(It.IsAny<int>()))
                .Returns(new List<WishList>
                {
                    new WishList { wishlistID = 1, userID = 1, productID = 101, productName = "Device 3", price = 1000.00m, CPU = "I7", GPU = "RTX 4050" }
                });

            
            storeData.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(2, "Device 2", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(3, "Ac 1", "30cm", 100.00m, ProductType.Accessories, "null"),
                    new Product(4, "Ac 2", "30cm", 100.00m, ProductType.Accessories, "null")
                });


            // Act
            var recommendations = algorithmManagement.RecommendProductsByUserWishlist(userID);

            // Assert
            Assert.IsNotNull(recommendations); // Ensure the result is not null
            Assert.AreEqual(2, recommendations.Count); 
            Assert.IsTrue(recommendations.Any(p => p.ProductID == 1)); 
            Assert.IsTrue(recommendations.Any(p => p.ProductID == 2)); 
            Assert.IsFalse(recommendations.Any(p => p.ProductID == 3)); 
            Assert.IsFalse(recommendations.Any(p => p.ProductID == 4)); 
        }

        [TestMethod]
        public void Test_RecommendProductsByUserWishlist_Returns_Empty_On_Empty_Wishlist()
        {
            // Arrange
            int userID = 1;

            orderData.Setup(m => m.GetWishlistByUserID(userID))
                .Returns(new List<WishList>()); // Empty wishlist

            storeData.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product(1, "Device 1", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(2, "Device 2", "30cm", 1050.00m, ProductType.Device, "null"),
                    new Product(3, "Ac 1", "30cm", 100.00m, ProductType.Accessories, "null"),
                    new Product(4, "Ac 2", "30cm", 100.00m, ProductType.Accessories, "null")
                });

            // Act
            var recommendations = algorithmManagement.RecommendProductsByUserWishlist(userID);

            // Assert
            Assert.IsNotNull(recommendations); 
            Assert.AreEqual(0, recommendations.Count); 
        }

        [TestMethod]
        public void Test_RecommendProductsByUserWishlist_Handles_Null_ProductList()
        {
            // Arrange
            int userID = 1;

            orderData.Setup(m => m.GetWishlistByUserID(userID))
                .Returns(new List<WishList>
                {
                    new WishList { wishlistID = 1, userID = 1, productID = 101, productName = "Device 3", price = 1000.00m, CPU = "I7", GPU = "RTX 4050" }
                });

            storeData.Setup(m => m.GetAllProducts())
                .Returns((List<Product>)null); //  a null product list

            // Act
            var recommendations = algorithmManagement.RecommendProductsByUserWishlist(userID);

            // Assert
            Assert.IsNotNull(recommendations); 
            Assert.AreEqual(0, recommendations.Count); 
        }


    }
}
