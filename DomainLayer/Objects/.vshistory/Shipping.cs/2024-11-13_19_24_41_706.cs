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
        private int shippingID;
        private string address;
        private string city;
        private string zipcode;
        private CountryList country;

        public Shipping(int shippingID, string address, string city, string zipcode, CountryList country)
        {
            this.address = address;
            this.shippingID = shippingID;
            this.city = city;
            this.zipcode = zipcode;
            this.country = country;

        }

        public int ShippingID
        { get { return shippingID; } }
        public string Address
        { get { return address; } }
        public string City
        { get { return city; } }
        public string Zipcode
        { get { return zipcode; } }
        public CountryList Country
        { get { return country; } }


    }
            
}
