using DomainLayer.Objects;

namespace DomainLayer
{
    public class Product
    {
        private int productID;
        private String productName;
        private String dimensions;
        private decimal price;
        private String description;
        private int stockAmount;
        private string image;
        private ProductType productType;
        private decimal averageRating;
        private int rating;
        

        public Product(int productID, String productName, String dimensions, decimal price, String description, String image)
        {
            this.productName = productName;
            this.dimensions = dimensions;
            this.price = price;
            this.description = description;
            this.image = image;
        }

        public Product(int productID, String productName, String dimensions, decimal price, String description, int stockAmount, String image) //for updating
        {
            this.productID = productID;
            this.productName = productName;
            this.dimensions = dimensions;
            this.price = price;
            this.description = description;
            this.stockAmount = stockAmount;
            this.image = image;
        }

        public Product(int productID, String productName, String dimensions, decimal price, ProductType productType, string image)
        {
            this.productID = productID;
            this.productName = productName;
            this.dimensions = dimensions;
            this.price = price;
            this.productType = productType;
            this.image = image;
        }

        public Product(String productName, String dimensions, decimal price, String description, ProductType productType, int stockAmount, string image)
        {
            this.productName = productName;
            this.dimensions = dimensions;
            this.price = price;
            this.description = description;
            this.productType = productType;
            this.stockAmount = stockAmount;
            this.image = image;
        }

        public Product(int productID)
        {
            this.productID = productID;
        }

        public Product(String productName, String dimensions, decimal price, String description, int stockAmount, string image)
        {
            this.productName = productName;
            this.dimensions = dimensions;
            this.price = price;
            this.description = description;
            this.stockAmount = stockAmount;
            this.image = image;
        }

        public Product(int productID, decimal price, ProductType productType)
        {
            this.productID = productID;
            this.price = price;
            this.productType= productType;
        }

        public Product(int productID, string productName, string image)
        {
            this.productName= productName;
            this.productID= productID;
            this.image= image;
        }

        public Product(int productID, string productName, int rating)
        {
            this.productName = productName;
            this.productID = productID;
            this.rating = rating;
        }



        public Product(int productID, string productName, decimal price, string image)
        {
            this.productName = productName;
            this.productID = productID;
            this.price = price;
            this.image = image;
        }



        public int ProductID
        { get { return productID; } }
        public String ProductName
        { get { return productName; } }
        public String Dimensions
        { get { return dimensions; } }
        public decimal Price
        { get { return price; } }
        public string Description
        { get { return description; } }
        public string Image
        { get { return image; } }
        public int StockAmount
        { get { return stockAmount; } }
        public ProductType ProductType
        { get { return productType; } }

        public decimal AverageRating
        { get { return averageRating; } }

        public virtual String details()
        {
            return $"{productName}, Price: {price} euros, Dimensions: {dimensions}";
        }
    }
}
