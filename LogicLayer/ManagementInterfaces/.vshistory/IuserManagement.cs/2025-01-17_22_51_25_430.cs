using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.ManagementInterfaces
{
    public interface IUserManagement
    {
        Task<bool> AuthenticateUser(string userName, string password);
        Task<int?> AuthenticateAndGetUserID(string userName, string password);
        void AddUser(string username, string firstName, string lastName, string password, string email, int phoneNumber, PersonEnum role);
        void AddEmployee(string username, string firstName, string lastName, string password, string email, int phoneNumber, PersonEnum role);
        public int GetUserID(string userName);
        bool UserHaveAddress(int userID);
        ShippingDetails GetShippingDetails(int userID);
        void UpdateAddress(string address, string city, string zipcode, CountryList country, int phoneNumber);
        void AddAddress(int userID, string address, string city, string zipcode, CountryList country, int phoneNumber);
        UserRegister GetUserDetails(int userID);
        void UpdatePersonalDetails(string userName, string firstName, string lastName, string password, string email, int phoneNumber);
        bool LoggedInEmployee(int userID);
    }
}
