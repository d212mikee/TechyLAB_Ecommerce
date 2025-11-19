using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ClassModels
{
    public class ProductDetails
    {
        public int productID {  get; set; }

        public string productName { get; set; }
        public string dimensions { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public string CPU { get; set; }
        public string GPU { get; set; }
        public string RAM { get; set; }
        public string storage { get; set; }
        public int stockAmount { get; set; }
        public string screenSize { get; set; }
        public string image { get; set; }
        public string material { get; set; }
        public string fragility { get; set; }

    }
}
