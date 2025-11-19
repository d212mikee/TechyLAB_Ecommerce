using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.Enums;

namespace DomainLayer.Objects
{
    public class Shipping
    {
        private int userID;
        private int shippingID;
        private string address;
        private string city;
        private string zipcode;
        private CountryList country;
        private int phoneNumber;

        public Shipping(int userID, string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            this.address = address;
            this.userID = userID;
            this.city = city;
            this.zipcode = zipcode;
            this.country = country;
            this.phoneNumber = phoneNumber;

        }

        public Shipping(string address, string city, string zipcode, CountryList country, int phoneNumber)
        {
            this.address = address;
            this.city = city;
            this.zipcode = zipcode;
            this.country = country;
            this.phoneNumber = phoneNumber;

        }

        public int UserID
        { get { return userID; } set { userID = value; } }
        public int ShippingID
        { get { return shippingID; } set { shippingID = value; } }
        public string Address
        { get { return address; } set { address = value; } }
        public string City
        { get { return city; } set { city = value; } }
        public string Zipcode
        { get { return zipcode; } set { zipcode = value; } }
        public CountryList Country
        { get { return country; } set { country = value; } }
        public int PhoneNumber
        { get { return phoneNumber; } set { phoneNumber = value; } }


    }
            
}
