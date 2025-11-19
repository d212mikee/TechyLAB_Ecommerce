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

        public Person(string userName, string firstname, string lastName, string password, string email, int phoneNumber)
        {
            this.userName = userName;
            this.password = password;
            this.email = email;
            this.phoneNumber = phoneNumber;
            this.firstname = firstname;
            this.lastName = lastName;
            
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
        public Person() { }

        public string UserName
        { get { return this.userName; } set { userName = value; } }
        public string Password
        { get { return this.password; } set { password = value; } }
        public string PasswordSalt
        {  get { return this.passwordSalt; } set { passwordSalt = value; } }
        public string PasswordHash
        {  get { return this.passwordHash; } set { passwordHash = value; } }
        public string Email
        { get { return this.email; } set { email = value; } }
        public string FirstName
        { get { return firstname; } set { firstname = value; } }
        public string LastName
        { get { return lastName; } set { lastName = value; } }
        public int PhoneNumber
        { get { return phoneNumber; } set { phoneNumber = value; } }
        public PersonEnum Role
        { get { return role; } set { role = value; } }
        public int UserID
        { get { return userID; } set { userID = value; } }
    }
}
