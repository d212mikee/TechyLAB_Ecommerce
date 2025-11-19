using DomainLayer.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer
{
    public class Accessories : Product, IDiscountType
    {
        private String material;
        private String fragility;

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

        public decimal newUser(Product product)
        {
            if (product is Accessories)
            {
                return product.Price * 90 / 100;
            }
            return product.Price; // No discount if not a Device
        }

        public decimal blackFriday(Product product)
        {
            if (product is Accessories)
            {
                return product.Price * 50 / 100;
            }
            return product.Price; // No discount if not a Device
        }

        public decimal yearEnd(Product product)
        {
            if (product is Accessories)
            {
                return product.Price * 60 / 100;
            }
            return product.Price; // No discount if not a Device
        }

        public decimal holidaySpecial(Product product)
        {
            if (product is Accessories)
            {
                return product.Price * 75 / 100;
            }
            return product.Price; // No discount if not a Device
        }

        public string Material
        { get { return material; } }

        public String Fragility
        { get { return fragility; } }

    }
}
