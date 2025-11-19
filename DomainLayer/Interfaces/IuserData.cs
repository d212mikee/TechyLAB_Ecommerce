using DomainLayer.ClassModels;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Interfaces
{
    public interface IUserData
    {
        Task<bool> AuthenticateUser(Person person);
        Task<int?> AuthenticateAndGetUserID(Person person);
        void AddUser(Person person);
        int GetUserID(Person person);
        bool UserHaveAddress(Person person);
        ShippingDetails GetShippingDetails(Person person);
        void UpdateAddress(Shipping shipping);
        UserRegister GetUserDetails(Person person);
        void UpdatePersonalDetails(int userID, Person person);
        void AddAddress(Shipping shipping);
        bool LoggedInEmployee(Person person);
    }
}
