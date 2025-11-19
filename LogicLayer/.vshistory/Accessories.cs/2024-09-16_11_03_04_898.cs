using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class Accessories : Product
    {
        private String material;
        private String fragility;

        public Accessories(String productName, String dimensions, decimal price, String description, String material, String fragility)
        : base(productName, dimensions, price, description)
        {
            this.material = material;
            this.fragility = fragility;
        }

        public override String details()
        {
            return base.details() + "Material: " + this.material + "Fragility: " + this.fragility;
        }

    }
}
