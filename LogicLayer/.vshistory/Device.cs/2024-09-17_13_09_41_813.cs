using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer
{
    public class Device : Product
    {
        private String screenSize { get; set; } //for passing to razor pages
        private String resolution { get; set; }
        private String storage { get; set; }
        private String RAM { get; set; }
        private String CPU { get; set; }
        private String GPU { get; set; }

        public Device(String productName, String dimensions, decimal price, String description, String screenSize, String resolution, String storage, String RAM, String CPU, String GPU)
        : base(productName, dimensions, price, description)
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
    }
}
