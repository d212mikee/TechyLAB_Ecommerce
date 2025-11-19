using LogicLayer;
using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.Management;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using DomainLayer.Enums;
using DomainLayer.Objects;
using DataAccess.TestRepo;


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
            

            // sample data for testing
            var person = new Person
            {
                UserName = "testuser",
                Password = "password",
                FirstName = "Test",
                LastName = "User",
                Email = "testuser@example.com",
                PhoneNumber = 123456789,
                Role = PersonEnum.User
            };
            userData.AddUser(person);

            userManagement = new UserManagement(userData, storeData);
        }
          

        [TestMethod]
        public async Task AuthenticateUser_ShouldReturnTrue_WhenCredentialsAreCorrect()
        {
            
            string username = "testuser";
            string password = "password";

            var result = await userManagement.AuthenticateUser(username, password);
           
            Assert.IsTrue(result );
        }

        [TestMethod]
        public async Task AuthenticateUser_ShouldThrowException_WhenUsernameIsEmpty()
        {
            var ex = await Assert.ThrowsExceptionAsync<ArgumentException>(
                async () => await userManagement.AuthenticateUser("", "password")
            );
            Assert.AreEqual("Username shouldn't be empty", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenUsernameIsShort()
        {
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("usr", "John", "Doe", "password", "johndoe@example.com", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Username must be at least 4 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenPasswordIsShort()
        {
            
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("username", "John", "Doe", "pass", "johndoe@example.com", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Password must be at least 6 characters long.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldThrowException_WhenEmailIsInvalid()
        {
            
            var ex = Assert.ThrowsException<ArgumentException>(
                () => userManagement.AddUser("username", "John", "Doe", "password123", "invalid-email", 123456789, PersonEnum.User)
            );
            Assert.AreEqual("Invalid email address.", ex.Message);
        }

        [TestMethod]
        public void AddUser_ShouldAddUser_WhenValidData()
        {    
            var person = new Person("username", "John", "Doe", "salt", "hashedpassword", "johndoe@example.com", 123456789, PersonEnum.User);
            
            userManagement.AddUser(person.UserName, person.FirstName, person.LastName, "password123", person.Email, person.PhoneNumber, person.Role);
            
        }

        [TestMethod]
        public void GetUserID_ShouldReturnCorrectID()
        {
            
            var person = new Person("testuser");
            

            int userID = userManagement.GetUserID("testuser");

            Assert.AreEqual(5, userID);
        }

        [TestMethod]
        public void UserHaveAddress_ShouldReturnTrue_WhenUserHasAddress()
        {
            var person = new Person(1);
            

            bool hasAddress = userManagement.UserHaveAddress(1);

   
            Assert.IsTrue(hasAddress);
        }

        [TestMethod]
        public void UpdateAddress_ShouldCallUserData()
        {
            
            var shipping = new Shipping("123 Street", "CityName", "12345", CountryList.Indonesia, 123456789);
            

            
            userManagement.UpdateAddress(shipping.Address, shipping.City, shipping.Zipcode, shipping.Country, shipping.PhoneNumber);

            
        }
    }
}