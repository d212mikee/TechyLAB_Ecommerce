using DomainLayer;
using DomainLayer.Interfaces;
using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class UserManagement : IUserManagement
    {
        private readonly IUserData userData;

        public UserManagement(IUserData userData)
        { 
            this.userData = userData; 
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


            Person person = new Person(username, fullName, lastName, password, email, phoneNumber, role);
            userData.AddUser(person);
        }

        public int GetUserID(string userName) 
        {
            Person person = new Person(userName);
            return userData.GetUserID(person);
        }
    }
}
