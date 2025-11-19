using DomainLayer.Interfaces;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer
{
    public class Device : Product
    {
        private Discount discount = new Discount();
        private String screenSize { get; set; } //for passing to razor pages
        private String resolution { get; set; }
        private String storage { get; set; }
        private String RAM { get; set; }
        private String CPU { get; set; }
        private String GPU { get; set; }
        

        public Device(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        : base(productName, dimensions, price, description, productType, stockAmount, image)
        {
            this.screenSize = screenSize;
            this.resolution = resolution;
            this.storage = storage;
            this.RAM = RAM;
            this.CPU = CPU;
            this.GPU = GPU;
        }

        public Device(String productName, String dimensions, decimal price, String description, int stockAmount, string image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        : base(productName, dimensions, price, description, stockAmount, image)
        {
            this.screenSize = screenSize;
            this.resolution = resolution;
            this.storage = storage;
            this.RAM = RAM;
            this.CPU = CPU;
            this.GPU = GPU;
        }

        public Device(int productID, String productName, String dimensions, decimal price, String description, String image, String screenSize, String storage, String RAM, String CPU, String GPU)
        : base(productID, productName, dimensions, price, description, image)
        {
            this.screenSize= screenSize;
            this.storage= storage;
            this.RAM = RAM;
            this.CPU = CPU;
            this.GPU = GPU;
        }

        public Device(int productID, String productName, String dimensions, decimal price, String description, String image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        : base(productID, productName, dimensions, price, description, image)
        {
            this.screenSize = screenSize;
            this.resolution = resolution;
            this.storage = storage;
            this.RAM = RAM;
            this.CPU = CPU;
            this.GPU = GPU;
        }

        public Device(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, String image, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        : base(productID, productName, dimensions, price, description, stockAmount, image)
        {
            this.screenSize = screenSize;
            this.resolution = resolution;
            this.storage = storage;
            this.RAM = RAM;
            this.CPU = CPU;
            this.GPU = GPU;
        }

        public override String details()
        {
            return base.details() + " CPU: " + this.CPU + "Screen Size: " + this.screenSize + "Storage: " + this.storage;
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

        public string ScreenSize
        { get { return screenSize; } }
        public String Resolution
        { get { return resolution; } }
        public String Storage
        { get { return storage; } }
        public String Ram
        { get { return RAM; } }
        public String Cpu
        { get { return CPU; } }
        public String Gpu
        { get { return GPU; } }
    }
}
