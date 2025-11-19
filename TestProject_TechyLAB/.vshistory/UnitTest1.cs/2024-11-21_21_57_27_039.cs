using LogicLayer;
using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DomainLayer.Enums;
using DomainLayer.Objects;


namespace TestProject_TechyLAB
{
    [TestClass]
    public class UnitTest1
    {
        private Mock<IUserData> mockUserData;
        private Mock<IStoreData> mockStoreData;
        private UserManagement userManagement;

        [TestInitialize]
        public void Initialize()
        {
            mockUserData = new Mock<IUserData>();
            mockStoreData = new Mock<IStoreData>();
            userManagement = new UserManagement(mockUserData.Object, mockStoreData.Object);
        }

        [TestMethod]
        public async Task AuthenticateUser_ShouldReturnTrue_WhenCredentialsAreCorrect()
        {
            // Arrange
            string username = "testuser";
            string password = "testpassword";
            mockUserData.Setup(u => u.AuthenticateUser(It.IsAny<Person>())).ReturnsAsync(true);

            // Act
            var result = await userManagement.AuthenticateUser(username, password);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public async Task AuthenticateUser_ShouldThrowException_WhenUsernameIsEmpty()
        {
            // Act & Assert
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
                async () => await userManagement.AuthenticateUser("", "password")
            );
            Assert.AreEqual("Username shouldn't be empty", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenUsernameIsShort()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("usr", "John", "Doe", "password", "johndoe@example.com", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Username must be at least 4 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenPasswordIsShort()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("username", "John", "Doe", "pass", "johndoe@example.com", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Password must be at least 6 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenEmailIsInvalid()
        {
            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("username", "John", "Doe", "password123", "invalid-email", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Invalid email address.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldAddUser_WhenValidData()
        {
            // Arrange
            var person = new Person("username", "John", "Doe", "salt", "hashedpassword", "johndoe@example.com", 123456789, PersonEnum.User);
            mockUserData.Setup(u => u.AddUser(It.IsAny<Person>())).Verifiable();

            // Act
            userManagement.AddUser(person.UserName, person.FirstName, person.LastName, "password123", person.Email, person.PhoneNumber, person.Role);

            // Assert
            mockUserData.Verify(u => u.AddUser(It.IsAny<Person>()), Times.Once);
        }

        [TestMethod]
        public void GetUserID_ShouldReturnCorrectID()
        {
            // Arrange
            var person = new Person("testuser");
            mockUserData.Setup(u => u.GetUserID(It.IsAny<Person>())).Returns(5);

            // Act
            int userID = userManagement.GetUserID("testuser");

            // Assert
            Assert.AreEqual(5, userID);
        }

        [TestMethod]
        public void UserHaveAddress_ShouldReturnTrue_WhenUserHasAddress()
        {
            // Arrange
            var person = new Person(1);
            mockUserData.Setup(u => u.UserHaveAddress(It.IsAny<Person>())).Returns(true);

            // Act
            bool hasAddress = userManagement.UserHaveAddress(1);

            // Assert
            Assert.IsTrue(hasAddress);
        }

        [TestMethod]
        public void UpdateAddress_ShouldCallUserData()
        {
            // Arrange
            var shipping = new Shipping("123 Street", "CityName", "12345", CountryList.Indonesia, 123456789);
            mockUserData.Setup(u => u.UpdateAddress(It.IsAny<Shipping>())).Verifiable();

            // Act
            userManagement.UpdateAddress(shipping.Address, shipping.City, shipping.Zipcode, shipping.Country, shipping.PhoneNumber);

            // Assert
            mockUserData.Verify(u => u.UpdateAddress(It.IsAny<Shipping>()), Times.Once);
        }
    }
}