using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ClassModels
{
    public class WishList
    {
        public int userID { get; set; } = default;
        public int productID { get; set; } = default;
        public string productName { get; set; } = default;
        public decimal price { get; set; } = default;
        public int wishlistID { get; set; } = default;
        public string CPU { get; set; } = default;
        public string GPU { get; set; } = default;
        public string resolution { get; set; } = default;
        public string material { get; set; } = default;
    }
}
