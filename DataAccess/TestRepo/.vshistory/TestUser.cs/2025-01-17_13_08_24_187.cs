using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer;
using Moq;

namespace DataAccess.TestRepo
{
    public class TestUser
    {
        public Mock<IUserData> GetMockUserData()
        {
            var mock = new Mock<IUserData>();

            // AuthenticateUser
            mock.Setup(m => m.AuthenticateUser(It.IsAny<Person>()))
                .ReturnsAsync(true); 

            // AuthenticateAndGetUserID
            mock.Setup(m => m.AuthenticateAndGetUserID(It.IsAny<Person>()))
                .ReturnsAsync((int?)1); // Simulate returning a user ID

            // AddUser
            mock.Setup(m => m.AddUser(It.IsAny<Person>()))
                .Verifiable(); // Verifiable setup for adding a user

            // GetUserID
            mock.Setup(m => m.GetUserID(It.IsAny<Person>()))
                .Returns(1); // Return a sample user ID

            // UserHaveAddress
            mock.Setup(m => m.UserHaveAddress(It.IsAny<Person>()))
                .Returns(true); // Simulate user having an address

            // GetShippingDetails
            mock.Setup(m => m.GetShippingDetails(It.IsAny<Person>()))
                .Returns(new ShippingDetails
                {
                    address = "123 Main St",
                    city = "Sample City",
                    zipcode = "12345",
                    country = CountryList.Netherlands,
                    phoneNumber = 0687838256
                }); // Return mock shipping details

            // UpdateAddress
            mock.Setup(m => m.UpdateAddress(It.IsAny<Shipping>()))
                .Verifiable(); // Verifiable setup for updating shipping address

            // AddAddress
            mock.Setup(m => m.AddAddress(It.IsAny<Shipping>()))
                .Verifiable(); // Verifiable setup for adding shipping address

            // LoggedInEmployee
            mock.Setup(m => m.LoggedInEmployee(It.IsAny<Person>()))
                .Returns(true); // Simulate logged-in employee check

            return mock;
        }

    }
}
