using LogicLayer;
using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DomainLayer.Enums;
using DomainLayer.Objects;
using DataAccess.TestRepo;
using LogicLayer.PasswordManagement;


namespace TestProject_TechyLAB
{
    [TestClass]
    public class UnitTest1
    {
        private Mock<IUserData> userData;
        private Mock<IStoreData> storeData;
        private UserManagement userManagement;

        [TestInitialize]
        public void Initialize()
        {
            var testUser = new TestUser();
            userData = testUser.GetMockUserData();

            var testStore = new TestStore();
            storeData = testStore.GetMockStoreData();

            userManagement = new UserManagement(userData.Object, storeData.Object);
        }

        [TestMethod]
        public async Task AuthenticateUser_ValidCredentials_ReturnsTrue()
        {
            // Arrange
            string userName = "testuser";
            string password = "password";

            // Act
            bool result = await userManagement.AuthenticateUser(userName, password);

            // Assert
            Assert.IsTrue(result); // Authentication should succeed
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task AuthenticateUser_EmptyUsername_ThrowsArgumentException()
        {
            // Arrange
            string userName = "";
            string password = "password";
            
            // Act
            await userManagement.AuthenticateUser(userName, password);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public async Task AuthenticateUser_EmptyPassword_ThrowsArgumentException()
        {
            // Arrange
            string userName = "testuser";
            string password = "";

            // Act
            await userManagement.AuthenticateUser(userName, password); 
        }

        [TestMethod]
        public async Task AuthenticateAndGetUserID_ValidCredentials_ReturnsUserID()
        {
            // Arrange
            string userName = "testuser";
            string password = "password";

            // Act
            int? userID = await userManagement.AuthenticateAndGetUserID(userName, password);

            // Assert
            Assert.IsNotNull(userID); 
            Assert.AreEqual(1, userID.Value); 
        }



    }


}
