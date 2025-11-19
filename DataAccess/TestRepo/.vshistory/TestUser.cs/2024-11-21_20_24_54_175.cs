using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using LogicLayer;

namespace DataAccess.TestRepo
{
    public class TestUser
    {
        private List<Person> users;
        private int nextUserID;

        public TestUser()
        {
            users = new List<Person>();
            nextUserID = 1;
        }

        public async Task<bool> AuthenticateUser(Person person)
        {
            await Task.Delay(100); // async delay
            return users.Any(u => u.UserName == person.UserName && u.Password == person.Password);
        }
    }
}
