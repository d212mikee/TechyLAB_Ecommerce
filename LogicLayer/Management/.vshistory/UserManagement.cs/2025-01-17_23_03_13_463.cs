using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer.ManagementInterfaces;
using LogicLayer.PasswordManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class UserManagement : IUserManagement
    {
        private readonly IUserData userData;
        private readonly IStoreData storeData;

        public UserManagement(IUserData userData, IStoreData storeData)
        { 
            this.userData = userData; 
            this.storeData = storeData;
        }

        public async Task<bool> AuthenticateUser(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("Username shouldn't be empty");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password shouldn't be empty");
            }

            Person person = new Person(userName, password);
            return await userData.AuthenticateUser(person);
        }

        public async Task<int?> AuthenticateAndGetUserID(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new ArgumentException("Username shouldn't be empty");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password shouldn't be empty");
            }

            Person person = new Person(userName, password);
            return await userData.AuthenticateAndGetUserID(person);
        }

        public void AddUser(string username, string fullName, string lastName, string password, string email, int phoneNumber, PersonEnum role)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
            {
                throw new ArgumentException("Username must be at least 4 characters long.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters long.");
            }

            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email address.");
            }
            role = PersonEnum.User;

            string salt = PasswordUtility.GenerateSalt();
            string hashedPassword = PasswordUtility.HashPassword(password, salt);

            Person person = new Person(username, fullName, lastName, salt, hashedPassword, email, phoneNumber, role);

            userData.AddUser(person);

        }

        public void AddEmployee(string username, string fullName, string lastName, string password, string email, int phoneNumber, PersonEnum role)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length < 4)
            {
                throw new ArgumentException("Username must be at least 4 characters long.");
            }

            if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            {
                throw new ArgumentException("Password must be at least 6 characters long.");
            }

            if (string.IsNullOrWhiteSpace(email) || !Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new ArgumentException("Invalid email address.");
            }


            string salt = PasswordUtility.GenerateSalt();
            string hashedPassword = PasswordUtility.HashPassword(password, salt);

            Person person = new Person(username, fullName, lastName, salt, hashedPassword, email, phoneNumber, role);

            userData.AddUser(person);

        }

        public int GetUserID(string userName) 
        {
            if (string.IsNullOrWhiteSpace(userName))
                throw new ArgumentException("User name cannot be null or empty.");

            Person person = new Person(userName);
            return userData.GetUserID(person);
        }

        public bool UserHaveAddress(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID);
            return userData.UserHaveAddress(person);
        }

        public ShippingDetails GetShippingDetails(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID);
            return userData.GetShippingDetails(person);
        
        
        }

        public void UpdateAddress(string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(zipcode))
                throw new ArgumentException("Zipcode cannot be null or empty.");
            
            if (phoneNumber <= 0)
                throw new ArgumentException("Invalid phone number.");

            Shipping shipping = new Shipping(address, city, zipcode, country, phoneNumber);
            userData.UpdateAddress(shipping);

        }

        public UserRegister GetUserDetails(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID);
            return userData.GetUserDetails(person);
        }

        public void UpdatePersonalDetails(string userName, string firstName, string lastName, string password, string email, int phoneNumber)
        {
            //if (string.IsNullOrWhiteSpace(userName))
            //    throw new ArgumentException("Username cannot be null or empty.");

            //if (string.IsNullOrWhiteSpace(firstName))
            //    throw new ArgumentException("FirstName cannot be null or empty.");

            //if (string.IsNullOrWhiteSpace(lastName))
            //    throw new ArgumentException("Lastname cannot be null or empty.");

            //if (string.IsNullOrWhiteSpace(password))
            //    throw new ArgumentException("Password cannot be null or empty.");

            //if (string.IsNullOrWhiteSpace(email))
            //    throw new ArgumentException("Email cannot be null or empty.");

            //if (phoneNumber <= 0)
            //    throw new ArgumentException("Invalid phone number.");

            Person person = new Person(userName, firstName, lastName, password, email, phoneNumber);
            userData.UpdatePersonalDetails(person);

        }

        public void AddAddress(int userID, string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("Address cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(city))
                throw new ArgumentException("City cannot be null or empty.");

            if (string.IsNullOrWhiteSpace(zipcode))
                throw new ArgumentException("Zipcode cannot be null or empty.");
            
            if (phoneNumber <= 0)
                throw new ArgumentException("Invalid phone number.");

            Shipping shipping = new Shipping(userID, address, city, zipcode, country, phoneNumber);
            userData.AddAddress(shipping);

        }

        public bool LoggedInEmployee(int userID)
        {
            if (userID <= 0)
                throw new ArgumentException("Invalid user ID.");

            Person person = new Person(userID); 
            return userData.LoggedInEmployee(person);
        }



    }
}
