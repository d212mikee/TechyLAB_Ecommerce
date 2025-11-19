using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer;

namespace DataAccess.TestRepo
{
    public class TestUser : IUserData
    {
        private List<Person> users;
        private int nextUserID;
        private List<Shipping> shippingDetails;
        private int nextShippingID;
        public IReadOnlyList<Person> Users => users;

        public TestUser()
        {
            users = new List<Person>();
            nextUserID = 1;
        }

        public async Task<bool> AuthenticateUser(Person person)
        {
            await Task.Delay(100); 
            return users.Any(u => u.UserName == person.UserName && u.Password == person.Password);
        }

        public async Task<int?> AuthenticateAndGetUserID(Person person)
        {
            await Task.Delay(100); // Simulate async operation
            var user = users.FirstOrDefault(u => u.UserName == person.UserName && u.Password == person.Password);
            return user?.UserID; // Return UserID if user exists, otherwise null
        }

        public void AddTestUser(Person person)
        {
            users.Add(person);
        }


        public void AddUser(Person person)
        {
            var newUser = new Person
            {
                UserName = person.UserName,
                FirstName = person.FirstName,
                LastName = person.LastName,
                PasswordSalt = person.PasswordSalt,
                PasswordHash = person.PasswordHash,
                Email = person.Email,
                PhoneNumber = person.PhoneNumber,
                Role = person.Role
            };
            users.Add(newUser);
        }

        public int GetUserID(Person person)
        {
            foreach (var user in users)
            {
                if (user.UserName == person.UserName)
                {
                    return user.UserID;
                }
            }
            return 0; 
        }

        public bool UserHaveAddress(Person person)
        {
            foreach (var shipping in shippingDetails)
            {
                if (shipping.UserID == person.UserID)
                {
                    return true;
                }
            }
            return false;
        }

        public ShippingDetails GetShippingDetails(Person person)
        {
            foreach (var shipping in shippingDetails)
            {
                if (shipping.UserID == person.UserID)
                {
                    return new ShippingDetails
                    {
                        address = shipping.Address,
                        city = shipping.City,
                        zipcode = shipping.Zipcode,
                        country = shipping.Country,
                        phoneNumber = shipping.PhoneNumber
                    };
                }
            }
            return null; // Return null if no details found
        }

        public void UpdateAddress(Shipping shipping)
        {
            foreach (var existingShipping in shippingDetails)
            {
                if (existingShipping.UserID == shipping.UserID)
                {
                    existingShipping.Address = shipping.Address;
                    existingShipping.City = shipping.City;
                    existingShipping.Zipcode = shipping.Zipcode;
                    existingShipping.Country = shipping.Country;
                    existingShipping.PhoneNumber = shipping.PhoneNumber;
                    return;
                }
            }
        }

        public void AddAddress(Shipping shipping)
        {
            shipping.ShippingID = nextShippingID++;
            shippingDetails.Add(shipping);
        }

        public bool LoggedInEmployee(Person person)
        {
            return person.Equals(this);
        }
    }
}
