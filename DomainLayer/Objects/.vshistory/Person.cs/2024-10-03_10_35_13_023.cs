using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer
{
    public  class Person
    {
        private int userID;
        private string userName;
        private string password;
        private string email;
        private int phoneNumber;
        private PersonEnum role;

        public Person(string userName, string password, string email, int phoneNumber, PersonEnum role) 
        {
            this.userName = userName;
            this.password = password;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.role = role;
        }

        public Person()
        {

        }


    }
}
