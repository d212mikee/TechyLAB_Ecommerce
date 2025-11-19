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
        private string lastName;
        private PersonEnum role {  get; set; }
        private string passwordSalt;
        private string passwordHash;

        public Person(string userName, string firstname, string lastName, string password, string email, int phoneNumber, PersonEnum role) 
        {
            this.userName = userName;
            this.password = password;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.firstname = firstname;
            this.lastName = lastName;
            this.role = role;
        }

        public Person(string userName, string firstname, string lastName, string passwordSalt, string passwordHash, string email, int phoneNumber, PersonEnum role)
        {
            this.userName = userName;
            this.passwordSalt = passwordSalt;
            this.passwordHash = passwordHash;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.firstname = firstname;
            this.lastName = lastName;
            this.role = role;
        }

        public Person(string userName, string password)
        {
            this.userName = userName;
            this.password = password;
        }

        public Person(string userName)
        {
            this.userName=userName;
        }

        public Person(int userID)
        { this.userID = userID; }

        public string UserName
        { get { return this.userName; } }
        public string Password
        { get { return this.password; } }
        public string PasswordSalt
        {  get { return this.passwordSalt; } }
        public string PasswordHash
        {  get { return this.passwordHash; } }
        public string Email
        { get { return this.email; } }
        public string FirstName
        { get { return firstname; } }
        public string LastName
        { get { return lastName; } }
        public int PhoneNumber
        { get { return phoneNumber; } }
        public PersonEnum Role
        { get { return role; } }
        public int UserID
        { get { return userID; } }
    }
}
