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
        private string firstname;
        private string lastname;
        private PersonEnum role;

        public Person(string userName, string firstname, string lastName, string password, string email, int phoneNumber, PersonEnum role) 
        {
            this.userName = userName;
            this.password = password;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.firstname = firstname;
            this.lastname = lastName;
            this.role = role;
        }

        public Person()
        {

        }

        public string UserName
        { get { return this.userName; } }
        public string Password
        { get { return this.password; } }


    }
}
