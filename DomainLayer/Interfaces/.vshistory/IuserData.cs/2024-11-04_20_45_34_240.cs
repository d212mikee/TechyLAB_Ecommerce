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
        void AddUser(Person person);
        int GetUserID(Person person);
    }
}
