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
        private IUserData userData;
        private IStoreData storeData;
        private UserManagement userManagement;

        [TestInitialize]
        public void Initialize()
        {
            userData = new TestUser(); 
            
            userManagement = new UserManagement(userData, storeData);
        }


        [TestMethod]
        public void AddUser_ShouldThrowException_WhenUsernameIsShort()
        {
            
            string username = "us";
            string fullName = "John";
            string lastName = "Doe";
            string password = "securepassword";
            string email = "johndoe@example.com";
            int phoneNumber = 123456789;
            PersonEnum role = PersonEnum.User;

            // Act & Assert
            var ex = Assert.ThrowsException<ArgumentException>(() =>
                userManagement.AddUser(username, fullName, lastName, password, email, phoneNumber, role)
            );

            // Assert Exception Message
            Assert.AreEqual("Username must be at least 4 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenPasswordIsShort()
        {
            
            string username = "validuser";
            string fullName = "John";
            string lastName = "Doe";
            string password = "pass";
            string email = "johndoe@example.com";
            int phoneNumber = 123456789;
            PersonEnum role = PersonEnum.User;

            
            var ex = Assert.ThrowsException<ArgumentException>(() =>
                userManagement.AddUser(username, fullName, lastName, password, email, phoneNumber, role)
            );

            
            Assert.AreEqual("Password must be at least 6 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenEmailIsInvalid()
        {
            
            string username = "validuser";
            string fullName = "John";
            string lastName = "Doe";
            string password = "securepassword";
            string email = "invalid-email";
            int phoneNumber = 123456789;
            PersonEnum role = PersonEnum.User;

            
            var ex = Assert.ThrowsException<ArgumentException>(() =>
                userManagement.AddUser(username, fullName, lastName, password, email, phoneNumber, role)
            );

            
            Assert.AreEqual("Invalid email address.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldAddUser_WhenValidData()
        {
            // Arrange
            string username = "validuser";
            string fullName = "John";
            string lastName = "Doe";
            string password = "securepassword";
            string email = "johndoe@example.com";
            int phoneNumber = 123456789;
            PersonEnum role = PersonEnum.User;

            // Act
            userManagement.AddUser(username, fullName, lastName, password, email, phoneNumber, role);

            // Assert
            var addedUser = ((TestUser)userData).Users.FirstOrDefault(u => u.UserName == username);
            Assert.IsNotNull(addedUser, "User should be added.");
            Assert.AreEqual(username, addedUser.UserName, "Username should match.");
            Assert.AreEqual(fullName, addedUser.FirstName, "First name should match.");
            Assert.AreEqual(lastName, addedUser.LastName, "Last name should match.");
            Assert.AreEqual(email, addedUser.Email, "Email should match.");
            Assert.AreEqual(phoneNumber, addedUser.PhoneNumber, "Phone number should match.");
            Assert.AreEqual(role, addedUser.Role, "Role should match.");
            string expectedHash = PasswordUtility.HashPassword(password, addedUser.PasswordSalt);
            Assert.AreEqual(expectedHash, addedUser.PasswordHash, "Password hash should be correctly generated.");
        }

        [TestMethod]
        public async Task AuthenticateAndGetUserID_ShouldThrowException_WhenUsernameIsEmpty()
        {
            
            string username = "";
            string password = "validpassword";

            
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                await userManagement.AuthenticateAndGetUserID(username, password)
            );

            // Assert Exception Message
            Assert.AreEqual("Username shouldn't be empty", ex.Message);
        }

        [TestMethod]
        public async Task AuthenticateAndGetUserID_ShouldThrowException_WhenPasswordIsEmpty()
        {
            
            string username = "validuser";
            string password = "";

            
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(async () =>
                await userManagement.AuthenticateAndGetUserID(username, password)
            );

            // Assert Exception Message
            Assert.AreEqual("Password shouldn't be empty", ex.Message);
        }

        [TestMethod]
        public async Task AuthenticateAndGetUserID_ShouldReturnUserID_WhenValidCredentials()
        {
            
            string username = "validuser";
            string password = "validpassword";
            var person = new Person
            {
                UserName = username,
                Password = password,
                UserID = 1
            };
            ((TestUser)userData).AddTestUser(person);

            
            var userID = await userManagement.AuthenticateAndGetUserID(username, password);


            Assert.IsNotNull(userID, "UserID should not be null for valid user.");
            Assert.AreEqual(person.UserID, userID, "UserID should match the expected value.");
        }
    }


}
