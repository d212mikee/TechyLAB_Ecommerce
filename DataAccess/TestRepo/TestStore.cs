using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;
using Moq;

namespace DataAccess.TestRepo
{
    public class TestStore
    {
        public Mock<IStoreData> GetMockStoreData()
        {
            var mock = new Mock<IStoreData>();

            // AddDevice
            mock.Setup(m => m.AddDevice(It.IsAny<Product>()))
                .Verifiable();

            // AddAccessories
            mock.Setup(m => m.AddAccessories(It.IsAny<Product>()))
                .Verifiable();

            // RemoveProduct
            mock.Setup(m => m.RemoveProduct(It.IsAny<Product>()))
                .Verifiable();

            // UpdateDevice
            mock.Setup(m => m.UpdateDevice(It.IsAny<Product>()))
                .Verifiable();

            // UpdateAccessories
            mock.Setup(m => m.UpdateAccessories(It.IsAny<Product>()))
                .Verifiable();

            // GetAllProducts
            mock.Setup(m => m.GetAllProducts())
                .Returns(new List<Product>
                {
                    new Product ( 1,  "Device 1",  "30cm",  1050.00m,  ProductType.Device,  "null" ),
                    new Product ( 2,  "Device 2",  "30cm",  1050.00m,  ProductType.Device,  "null" ),
                    new Product ( 3,  "Ac 1",  "30cm",  100.00m,  ProductType.Accessories,  "null" ),
                    new Product ( 4,  "Ac 2",  "30cm",  100.00m,  ProductType.Accessories,  "null" )
                });

            // GetAllDevices
            mock.Setup(m => m.GetAllDevices())
                .ReturnsAsync(new List<Product>
                {
                    new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" ),
                    new Device ( 2,  "Device 2",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "R7", "RTX 4050" ),
                    new Device ( 101,  "Device 3",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 4050" )
                    
                });

            // GetAllAccessories
            mock.Setup(m => m.GetAllAccessories())
                .ReturnsAsync(new List<Product>
                {
                    new Accessories ( 3,  "Ac 1",  "30cm",  100.00m, "Best Laptop",  "null", "Aluminium", "Yes" ),
                    new Accessories ( 4,  "Ac 2",  "30cm",  100.00m, "Best Laptop",  "null", "Plastic", "No" )
                });

            // GetDeviceDetails (by ID)
            mock.Setup(m => m.GetDeviceDetails(It.IsAny<int>()))
                .Returns(new ProductDetails { productName = "Device 1", dimensions = "30cm", price = 100.00m, image = "null", CPU = "I7", GPU = "RTX 4070", storage = "1TB", RAM = "16GB", stockAmount = 50, productID = 1 });

            // GetDeviceDetails (by name)
            mock.Setup(m => m.GetDeviceDetails(It.IsAny<string>()))
                .Returns(new ProductDetails { productName = "Device 1", dimensions = "30cm", price = 100.00m, image = "null", description = "the best", CPU = "I7", GPU = "RTX 4070", storage = "1TB", RAM = "16GB", stockAmount = 50, productID = 1 });

            // GetAccessoriesDetails
            mock.Setup(m => m.GetAccessoriesDetails(It.IsAny<string>()))
                .Returns(new ProductDetails { productName = "Ac 1", dimensions = "30cm", price = 100.00m, image = "null", description = "the best", material = "plastic", fragility = "yes", stockAmount = 50, productID = 3 });

            // GetDeviceById
            mock.Setup(m => m.GetDeviceById(It.IsAny<int>()))
                .Returns(() =>
                {
                    var dataTable = new DataTable();
                    dataTable.Columns.Add("productName", typeof(string));
                    dataTable.Columns.Add("dimensions", typeof(string));
                    dataTable.Columns.Add("price", typeof(decimal));
                    dataTable.Columns.Add("description", typeof(string));
                    dataTable.Columns.Add("stockAmount", typeof(int));
                    dataTable.Columns.Add("image", typeof(string));
                    dataTable.Columns.Add("screenSize", typeof(string));
                    dataTable.Columns.Add("resolution", typeof(string));
                    dataTable.Columns.Add("storage", typeof(string));
                    dataTable.Columns.Add("RAM", typeof(string));
                    dataTable.Columns.Add("CPU", typeof(string));
                    dataTable.Columns.Add("GPU", typeof(string));

                    
                    dataTable.Rows.Add("Device 1", "15.6x9.3x0.7", 100.00m, "High-end device", 10, "imagePath.jpg", "15.6 inch", "1920x1080", "1TB", "16GB", "Intel i7", "NVIDIA GTX");

                    return dataTable.Rows[0]; // Return the first DataRow
                });

            // GetAccessoriesById
            mock.Setup(m => m.GetAccessoriesById(It.IsAny<int>()))
                .Returns(() =>
                {
                    var dataTable = new DataTable();
                    dataTable.Columns.Add("productName", typeof(string));
                    dataTable.Columns.Add("dimensions", typeof(string));
                    dataTable.Columns.Add("price", typeof(decimal));
                    dataTable.Columns.Add("description", typeof(string));
                    dataTable.Columns.Add("stockAmount", typeof(int));
                    dataTable.Columns.Add("image", typeof(string));

                    
                    dataTable.Rows.Add("Accessory 1", "5x3x0.5", 20.00m, "Useful accessory", 50, "accessoryImage.jpg");

                    return dataTable.Rows[0]; // Return the first DataRow
                });

            // GetProductID
            mock.Setup(m => m.GetProductID(It.IsAny<string>()))
                .Returns(1);

            // DecreaseStock
            mock.Setup(m => m.DecreaseStock(It.IsAny<Product>()))
                .Verifiable();

            // GetProductByID
            mock.Setup(m => m.GetProductByID(It.IsAny<int>()))
                .Returns((int productID) =>
                {
                    
                    var productType = ProductType.Device; // Replace with an appropriate ProductType, like Device or Accessories
                    return new Product(productID, 100.00m, productType); 
                });

            // UpdateProductPrice
            mock.Setup(m => m.UpdateProductPrice(It.IsAny<int>(), It.IsAny<decimal>()))
                .Verifiable();

            // ResetPriceToOriginal
            mock.Setup(m => m.ResetPriceToOriginal(It.IsAny<int>()))
                .Verifiable();

            // GetPurchasedProducts
            mock.Setup(m => m.GetPurchasedProducts())
                .Returns(new List<Product>
                {
                    new Product (  1,  "Device 1",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  2,  "Device 2",  "null" ),
                    new Product (  1,  "Device 1",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  3,  "Device 3",  "null" ),
                    new Product (  4,  "Device 4",  "null" ),
                    new Product (  4,  "Device 4",  "null" ),
                    new Product (  5,  "Device 5",  "null" ),
                    new Product (  6,  "Device 6",  "null" )
               });

            // GetProductDetailsByID
            mock.Setup(m => m.GetProductDetailsByID(It.IsAny<int>()))
                .Returns(new Product ( 1, "Device 1", 100.00m, "null"));

            // GetRatedProducts
            mock.Setup(m => m.GetRatedProducts())
                .Returns(new List<Product>
                {
                    new Product ( 1, "Device 1", 4 )
                });

            // GetAllFilteredDevices
            mock.Setup(m => m.GetAllFilteredDevices(It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((new List<Product>
                {
                    new Device ( 1,  "Device 1",  "30cm",  1000.00m, "Best Laptop",  "null", "15.6 inch", "512GB", "16GB", "I7", "RTX 3050" )
                }, 1));

            // GetAllFilteredAccessories
            mock.Setup(m => m.GetAllFilteredAccessories(It.IsAny<string>(), It.IsAny<decimal?>(), It.IsAny<decimal?>(), It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((new List<Product>
                {
                    new Accessories ( 3,  "Ac 1",  "30cm",  100.00m, "Best Laptop",  "null", "Aluminium", "Yes" )
                }, 1));

            // GetAllDeviceCPUs
            mock.Setup(m => m.GetAllDeviceCPUs())
                .Returns(new List<string> { "I7", "R7" });

            // UpdateDeviceCPUTable
            mock.Setup(m => m.UpdateDeviceCPUTable())
                .Verifiable();

            // GetDeviceCPUList
            mock.Setup(m => m.GetDeviceCPUList())
                .Returns(new List<(int, string)>
                {
                    (1, "I7"),
                    (2, "R7")
                });

            // AddEquivalentCPU
            mock.Setup(m => m.AddEquivalentCPU(It.IsAny<int>(), It.IsAny<int>()))
                .Verifiable();

            // GetEquivalentCPUList
            mock.Setup(m => m.GetEquivalentCPUList(It.IsAny<int>()))
                .Returns(new List<(int, int, string)>
                {
                    (1, 2, "R7")
                });

            // GetCPUnameById
            mock.Setup(m => m.GetCPUnameById(It.IsAny<int>()))
                .Returns(new DataTable());

            // RemoveEquivalentCPU
            mock.Setup(m => m.RemoveEquivalentCPU(It.IsAny<int>()))
                .Verifiable();

            // GetEquivalentCPU
            mock.Setup(m => m.GetEquivalentCPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "R7" });

            // GetAllDeviceGPUs
            mock.Setup(m => m.GetAllDeviceGPUs())
                .Returns(new List<string> { "RTX 3050", "RTX 4070", "RTX3080", "RTX 2060", "RX 5600M" });

            // UpdateDeviceGPUTable
            mock.Setup(m => m.UpdateDeviceGPUTable())
                .Verifiable();

            // GetDeviceGPUList
            mock.Setup(m => m.GetDeviceGPUList())
                .Returns(new List<(int, string)>
                {
                    (1, "RTX 3050"),
                    (2, "RTX 4070"),
                    (3, "RTX 3080"),
                    (4, "RTX 2060"),
                    (5, "RX 5600M"),
                });

            // AddEquivalentGPU
            mock.Setup(m => m.AddEquivalentGPU(It.IsAny<int>(), It.IsAny<int>()))
                .Verifiable();

            // GetEquivalentGPUList
            mock.Setup(m => m.GetEquivalentGPUList(It.IsAny<int>()))
                .Returns(new List<(int, int, string)>
                {
                    (1, 2, "4070")
                });

            // GetGPUnameById
            mock.Setup(m => m.GetCPUnameById(It.IsAny<int>()))
                .Returns(new DataTable());

            // RemoveEquivalentGPU
            mock.Setup(m => m.RemoveEquivalentGPU(It.IsAny<int>()))
                .Verifiable();

            // GetEquivalentGPU
            mock.Setup(m => m.GetEquivalentGPU(It.IsAny<string>()))
                .ReturnsAsync(new List<string> { "RTX 2060", "RTX 3050" });


            return mock;

        }
    }
}
