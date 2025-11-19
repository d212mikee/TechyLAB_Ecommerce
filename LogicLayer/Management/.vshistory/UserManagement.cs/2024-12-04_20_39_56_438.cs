using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Enums;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer.ManagementInterfaces;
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

            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            string passwordSalt = Convert.ToBase64String(saltBytes);

            // Hash the password with the salt
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password + passwordSalt);
                byte[] hashedPasswordBytes = sha256.ComputeHash(passwordBytes);
                string passwordHash = Convert.ToBase64String(hashedPasswordBytes);


                Person person = new Person(username, fullName, lastName, passwordSalt, passwordHash, email, phoneNumber, role);

                userData.AddUser(person);
            }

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
            

            byte[] saltBytes = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(saltBytes);
            }
            string passwordSalt = Convert.ToBase64String(saltBytes);

            // Hash the password with the salt
            using (var sha256 = SHA256.Create())
            {
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password + passwordSalt);
                byte[] hashedPasswordBytes = sha256.ComputeHash(passwordBytes);
                string passwordHash = Convert.ToBase64String(hashedPasswordBytes);


                Person person = new Person(username, fullName, lastName, passwordSalt, passwordHash, email, phoneNumber, role);

                userData.AddUser(person);
            }

        }

        public int GetUserID(string userName) 
        {
            Person person = new Person(userName);
            return userData.GetUserID(person);
        }

        public bool UserHaveAddress(int userID)
        {
            Person person = new Person(userID);
            return userData.UserHaveAddress(person);
        }

        public ShippingDetails GetShippingDetails(int userID)
        {
            Person person = new Person(userID);
            return userData.GetShippingDetails(person);
        
        
        }

        public void UpdateAddress(string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            Shipping shipping = new Shipping(address, city, zipcode, country, phoneNumber);
            userData.UpdateAddress(shipping);

        }

        public void AddAddress(int userID, string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            Shipping shipping = new Shipping(userID, address, city, zipcode, country, phoneNumber);
            userData.AddAddress(shipping);

        }

        public bool LoggedInEmployee(int userID)
        {
            Person person = new Person(userID); 
            return userData.LoggedInEmployee(person);
        }



    }
}
