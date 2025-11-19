using DomainLayer.Interfaces;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer
{
    public class Accessories : Product
    {
        private String material;
        private String fragility;
        private Discount discount = new Discount();

        public Accessories(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String material, String fragility)
        : base(productName, dimensions, price, description, productType, stockAmount, image)
        {
            this.material = material;
            this.fragility = fragility;
        }

        public Accessories(int productID, String productName, String dimensions, decimal price, String description, string image, String material, String fragility)
        : base(productID, productName, dimensions, price, description, image)
        {
            this.material = material;
            this.fragility = fragility;
        }

        public override String details()
        {
            return base.details() + "Material: " + this.material + "Fragility: " + this.fragility;
        }

        public decimal ApplyDiscount(string discountType)
        {
            switch (discountType)
            {
                case "BlackFriday":
                    return discount.blackFriday(this);
                case "YearEnd":
                    return discount.yearEnd(this);
                case "HolidaySpecial":
                    return discount.holidaySpecial(this);
                default:
                    return Price; // No discount if type is unrecognized
            }
        }

        public string Material
        { get { return material; } }

        public String Fragility
        { get { return fragility; } }

    }
}
