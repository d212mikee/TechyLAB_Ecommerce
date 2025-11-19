using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.ClassModels
{
    public class OrderList
    {
        public int orderID { get; set; } = default!;
        public int userID { get; set; } = default;
        public decimal totalPrice { get; set; } = default;
        public int productID { get; set; } = default;
        public string productName { get; set; } = default;
        public decimal price { get; set; } = default;
        public DateTime OrderDate { get; set; } = default;
        public StatusEnum status { get; set; }
    }
}
