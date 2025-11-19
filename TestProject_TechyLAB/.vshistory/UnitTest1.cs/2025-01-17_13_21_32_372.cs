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
using DomainLayer.ClassModels;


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
            Assert.AreEqual(2, userID.Value); 
        }

        [TestMethod]
        public void AddUser_ValidData_AddsUser()
        {
            // Arrange
            string userName = "newuser";
            string fullName = "New User";
            string lastName = "Last Name";
            string password = "securepassword";
            string email = "newuser@example.com";
            int phoneNumber = 1234567890;
            PersonEnum role = PersonEnum.User;

            // Act
            userManagement.AddUser(userName, fullName, lastName, password, email, phoneNumber, role);

            // Assert
            userData.Verify(m => m.AddUser(It.IsAny<Person>()), Times.Once); // Verify AddUser was called
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddUser_InvalidUsername_ThrowsArgumentException()
        {
            // Arrange
            string userName = "usr"; // (less than 4 characters)
            string fullName = "Invalid User";
            string lastName = "Last Name";
            string password = "securepassword";
            string email = "invaliduser@example.com";
            int phoneNumber = 1234567890;
            PersonEnum role = PersonEnum.User;

            // Act
            userManagement.AddUser(userName, fullName, lastName, password, email, phoneNumber, role);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void AddUser_InvalidPassword_ThrowsArgumentException()
        {
            // Arrange
            string userName = "validuser";
            string fullName = "Valid User";
            string lastName = "Last Name";
            string password = "123"; // (less than 6 characters)
            string email = "validuser@example.com";
            int phoneNumber = 1234567890;
            PersonEnum role = PersonEnum.User;

            // Act
            userManagement.AddUser(userName, fullName, lastName, password, email, phoneNumber, role);
        }

        [TestMethod]
        public void GetUserID_ValidUserName_ReturnsUserID()
        {
            // Arrange
            string userName = "testuser";

            // Act
            int userID = userManagement.GetUserID(userName);

            // Assert
            Assert.AreEqual(1, userID); 
        }

        [TestMethod]
        public void UserHaveAddress_ExistingUser_ReturnsTrue()
        {
            // Arrange
            int userID = 1;

            // Act
            bool result = userManagement.UserHaveAddress(userID);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void GetShippingDetails_ExistingUser_ReturnsShippingDetails()
        {
            // Arrange
            int userID = 1;

            // Act
            ShippingDetails details = userManagement.GetShippingDetails(userID);

            // Assert
            Assert.IsNotNull(details);
            Assert.AreEqual("123 Main St", details.address); 
        }

        [TestMethod]
        public void UpdateAddress_ValidShippingDetails_CallsUpdateAddress()
        {
            // Arrange
            string address = "New Address";
            string city = "New City";
            string zipcode = "54321";
            CountryList country = CountryList.Netherlands;
            int phoneNumber = 987654321;

            // Act
            userManagement.UpdateAddress(address, city, zipcode, country, phoneNumber);

            // Assert
            userData.Verify(m => m.UpdateAddress(It.IsAny<Shipping>()), Times.Once); // Verify UpdateAddress was called
        }

        [TestMethod]
        public void AddAddress_ValidShippingDetails_CallsAddAddress()
        {
            // Arrange
            int userID = 1;
            string address = "New Address";
            string city = "New City";
            string zipcode = "54321";
            CountryList country = CountryList.Netherlands;
            int phoneNumber = 987654321;

            // Act
            userManagement.AddAddress(userID, address, city, zipcode, country, phoneNumber);

            // Assert
            userData.Verify(m => m.AddAddress(It.IsAny<Shipping>()), Times.Once); // Verify AddAddress was called
        }

        [TestMethod]
        public void LoggedInEmployee_ValidUserID_ReturnsTrue()
        {
            // Arrange
            int userID = 1;

            // Act
            bool result = userManagement.LoggedInEmployee(userID);

            // Assert
            Assert.IsTrue(result); // Mocked logged-in employee
        }



    }


}
