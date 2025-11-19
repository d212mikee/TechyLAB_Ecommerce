using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Objects;
using LogicLayer;
using Microsoft.Extensions.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Runtime.Intrinsics.Arm;
using System.Transactions;
using static System.Net.Mime.MediaTypeNames;

namespace DataAccess
{
    public class StoreDAL : IStoreData
    {
        private readonly string connectionString;

        public StoreDAL(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AddDevice(Product device)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {

                    try
                    {
                        
                        string ProductQuery = @"INSERT INTO Product (productName, dimensions, price, originalPrice, description, productType, stockAmount, image)
                                              OUTPUT INSERTED.productID
                                              VALUES (@ProductName, @Dimensions, @Price, @OriginalPrice, @Description, @ProductType, @StockAmount, @Image)";

                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);

                        productCommand.Parameters.AddWithValue("@ProductName", device.ProductName);
                        productCommand.Parameters.AddWithValue("@Dimensions", device.Dimensions);
                        productCommand.Parameters.AddWithValue("@Price", device.Price);
                        productCommand.Parameters.AddWithValue("@OriginalPrice", device.Price);
                        productCommand.Parameters.AddWithValue("@Description", device.Description);
                        productCommand.Parameters.AddWithValue("@ProductType", device.ProductType);
                        productCommand.Parameters.AddWithValue("@StockAmount", device.StockAmount);
                        productCommand.Parameters.AddWithValue("@image", device.Image);

                        
                        int productID = (int)productCommand.ExecuteScalar();

                        
                        string DeviceQuery = @"INSERT INTO Device (productID, screenSize, resolution, storage, RAM, CPU, GPU)
                                             VALUES (@ProductID, @ScreenSize, @Resolution, @Storage, @RAM, @CPU, @GPU)";

                        SqlCommand deviceCommand = new SqlCommand(DeviceQuery, connection, transaction);
                        deviceCommand.Parameters.AddWithValue("@ProductID", productID); 
                        deviceCommand.Parameters.AddWithValue("@ScreenSize", ((Device)device).ScreenSize);
                        deviceCommand.Parameters.AddWithValue("@Resolution", ((Device)device).Resolution);
                        deviceCommand.Parameters.AddWithValue("@Storage", ((Device)device).Storage);
                        deviceCommand.Parameters.AddWithValue("@RAM", ((Device)device).Ram);
                        deviceCommand.Parameters.AddWithValue("@CPU", ((Device)device).Cpu);
                        deviceCommand.Parameters.AddWithValue("@GPU", ((Device)device).Gpu);

                        deviceCommand.ExecuteNonQuery();


                        transaction.Commit();
                    }
                    catch (SqlException sqlEx)
                    {
                        transaction.Rollback();
                        if (sqlEx.Number == 4060) // Invalid database
                        {
                            throw new Exception("The database name is incorrect or does not exist: " + sqlEx.Message);
                        }
                        else
                        {
                            throw new Exception("A database error occurred: " + sqlEx.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while adding the device: " + ex.Message);
                    }
                }
            }
        }

        public void AddAccessories(Product accessories)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {   

                    try
                    {
                       
                        string ProductQuery = @"INSERT INTO Product (productName, dimensions, price, originalPrice, description, productType, stockAmount, image)
                                              OUTPUT INSERTED.productID
                                              VALUES (@ProductName, @Dimensions, @Price, @OriginalPrice, @Description, @ProductType, @StockAmount, @Image)";

                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);

                        productCommand.Parameters.AddWithValue("@ProductName", accessories.ProductName);
                        productCommand.Parameters.AddWithValue("@Dimensions", accessories.Dimensions);
                        productCommand.Parameters.AddWithValue("@Price", accessories.Price);
                        productCommand.Parameters.AddWithValue("@OriginalPrice", accessories.Price);
                        productCommand.Parameters.AddWithValue("@Description", accessories.Description);
                        productCommand.Parameters.AddWithValue("@ProductType", accessories.ProductType);
                        productCommand.Parameters.AddWithValue("@StockAmount", accessories.StockAmount);
                        productCommand.Parameters.AddWithValue("@Image", accessories.Image);

                        
                        int productID = (int)productCommand.ExecuteScalar();

                        
                        string DeviceQuery = @"INSERT INTO Accessories (productID, material, fragility)
                                             VALUES (@ProductID, @Material, @Fragility)";

                        SqlCommand deviceCommand = new SqlCommand(DeviceQuery, connection, transaction);
                        deviceCommand.Parameters.AddWithValue("@ProductID", productID);
                        deviceCommand.Parameters.AddWithValue("@Material", ((Accessories)accessories).Material);
                        deviceCommand.Parameters.AddWithValue("@Fragility", ((Accessories)accessories).Fragility);

                        deviceCommand.ExecuteNonQuery();


                        transaction.Commit();
                    }
                    catch (SqlException sqlEx)
                    {
                        transaction.Rollback();
                        if (sqlEx.Number == 4060) // Invalid database
                        {
                            throw new Exception("The database name is incorrect or does not exist: " + sqlEx.Message);
                        }
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while adding the device: " + ex.Message);
                    }
                }
            }
        }

        public void RemoveProduct(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        
                        if (product.ProductType == ProductType.Device)
                        {
                            string deleteDeviceQuery = @"DELETE FROM Device WHERE productID = @ProductID";
                            using (SqlCommand deviceCommand = new SqlCommand(deleteDeviceQuery, connection, transaction))
                            {
                                deviceCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
                                deviceCommand.ExecuteNonQuery();
                            }
                        }
                        else if (product.ProductType == ProductType.Accessories)
                        {
                            string deleteAccessoriesQuery = @"DELETE FROM Accessories WHERE productID = @ProductID";
                            using (SqlCommand accessoriesCommand = new SqlCommand(deleteAccessoriesQuery, connection, transaction))
                            {
                                accessoriesCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
                                accessoriesCommand.ExecuteNonQuery();
                            }
                        }

                        string deleteReviewQuery = @"DELETE FROM Review WHERE productID = @ProductID";
                        using (SqlCommand reviewCommand = new SqlCommand(deleteReviewQuery, connection, transaction))
                        {
                            reviewCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
                            reviewCommand.ExecuteNonQuery();
                        }


                        string deleteProductQuery = @"DELETE FROM Product WHERE productID = @ProductID";
                        using (SqlCommand productCommand = new SqlCommand(deleteProductQuery, connection, transaction))
                        {
                            productCommand.Parameters.AddWithValue("@ProductID", product.ProductID);
                            productCommand.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while removing product: " + ex.Message);
                    }
                }
            }
        }

        public List<Product> GetAllProducts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewProducts = new List<Product>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"SELECT productID, productName, dimensions, price, productType, image FROM Product";

                        SqlCommand command = new SqlCommand(query, connection);
                        
                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var product = new Product(
                                    productID: Convert.ToInt32(reader["productID"]),
                                    productName: reader["productName"].ToString(),
                                    dimensions: reader["dimensions"].ToString(),
                                    price: Convert.ToDecimal(reader["price"]),
                                    productType: (ProductType)Enum.Parse(typeof(ProductType), reader["productType"].ToString()),
                                    image: reader.IsDBNull(5) ? null : reader["image"].ToString());
                                    

                                viewProducts.Add(product);
                            }
                        }

                        
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        
                        transaction.Rollback();
                        throw;
                    }

                    return viewProducts;
                }
            }
        }

        public List<Product> GetAllProductsForDesktop()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewProducts = new List<Product>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"SELECT productID, productName, dimensions, price, originalPrice, productType, image FROM Product";

                        SqlCommand command = new SqlCommand(query, connection);

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var product = new Product(
                                    productID: Convert.ToInt32(reader["productID"]),
                                    productName: reader["productName"].ToString(),
                                    dimensions: reader["dimensions"].ToString(),
                                    price: Convert.ToDecimal(reader["price"]),
                                    originalPrice: Convert.ToDecimal(reader["originalPrice"]),
                                    productType: (ProductType)Enum.Parse(typeof(ProductType), reader["productType"].ToString()),
                                    image: reader.IsDBNull(5) ? null : reader["image"].ToString());


                                viewProducts.Add(product);
                            }
                        }


                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return viewProducts;
                }
            }
        }

        public async Task<List<Product>> GetAllDevices()
        {
            List<Product> products = new List<Product>();

            string query = @"SELECT p.productID, p.productName, p.dimensions, p.price, p.description, p.image, d.screenSize, d.storage, d.RAM, d.CPU, d.GPU 
                             FROM Product p
                             INNER JOIN Device d ON p.productID = d.productID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int productID = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            string dimensions = reader.GetString(2);
                            decimal price = reader.GetDecimal(3);
                            string description = reader.GetString(4);
                            string image = !reader.IsDBNull(5) ? reader.GetString(5) : null;
                            string screenSize = reader.GetString(6);
                            string storage = reader.GetString(7);
                            string RAM = reader.GetString(8);
                            string CPU = reader.GetString(9);
                            string GPU = reader.GetString(10);

                            Product device = new Device(productID, productName, dimensions, price, description, image, screenSize, storage, RAM, CPU, GPU);
                            products.Add(device);
                        }
                    }
                }
            }
            return products;
        }

        public async Task<List<Product>> GetAllAccessories()
        {
            List<Product> products = new List<Product>();

            string query = @"SELECT p.productID, p.productName, p.dimensions, p.price, p.description, p.image, a.material, a.fragility
                             FROM Product p
                             INNER JOIN Accessories a ON p.productID = a.productID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int productID = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            string dimensions = reader.GetString(2);
                            decimal price = reader.GetDecimal(3);
                            string description = reader.GetString(4);
                            string image = !reader.IsDBNull(5) ? reader.GetString(5) : null;
                            string material = reader.GetString(6);
                            string fragility = reader.GetString(7);
                            

                            Product device = new Accessories(productID, productName, dimensions, price, description, image, material, fragility);
                            products.Add(device);
                        }
                    }
                }
            }
            return products;
        }

        public void UpdateDevice(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    string ProductQuery = @"
                    UPDATE [Product]
                        SET productName = @productName,
                            dimensions = @dimensions,
                            price = @price,
                            originalPrice = @originalPrice,
                            description = @description,
                            stockAmount = @stockAmount,
                            image = @image
                        WHERE productID = @productID";

                    string DeviceQuery = @"
                    UPDATE Device
                        SET screenSize = @screenSize,
                                resolution = @resolution,
                                storage = @storage,
                                RAM = @RAM,
                                CPU = @CPU,
                                GPU = @GPU
                        WHERE productID = @productID";

                    try
                    {
                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);
                        productCommand.Parameters.AddWithValue("@productName", product.ProductName);
                        productCommand.Parameters.AddWithValue("@dimensions", product.Dimensions);
                        productCommand.Parameters.AddWithValue("@price", product.Price);
                        productCommand.Parameters.AddWithValue("@originalPrice", product.Price);
                        productCommand.Parameters.AddWithValue("@description", product.Description);
                        productCommand.Parameters.AddWithValue("@stockAmount", product.StockAmount);
                        productCommand.Parameters.AddWithValue("@image", product.Image);
                        productCommand.Parameters.AddWithValue("@productID", product.ProductID);
                        productCommand.ExecuteNonQuery();

                        // Set up device update command
                        SqlCommand deviceCommand = new SqlCommand(DeviceQuery, connection, transaction);
                        deviceCommand.Parameters.AddWithValue("@screenSize", ((Device)product).ScreenSize);
                        deviceCommand.Parameters.AddWithValue("@resolution", ((Device)product).Resolution);
                        deviceCommand.Parameters.AddWithValue("@storage", ((Device)product).Storage);
                        deviceCommand.Parameters.AddWithValue("@RAM", ((Device)product).Ram);
                        deviceCommand.Parameters.AddWithValue("@CPU", ((Device)product).Cpu);
                        deviceCommand.Parameters.AddWithValue("@GPU", ((Device)product).Gpu);
                        deviceCommand.Parameters.AddWithValue("@productID", product.ProductID);
                        deviceCommand.ExecuteNonQuery();

                        // Commit transaction if successful
                        transaction.Commit();

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Exception: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public void UpdateAccessories(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    string ProductQuery = @"
                    UPDATE [Product]
                        SET productName = @productName,
                            dimensions = @dimensions,
                            price = @price,
                            originalPrice = @originalPrice,
                            description = @description,
                            stockAmount = @stockAmount,
                            image = @image
                        WHERE productID = @productID";

                    string DeviceQuery = @"
                    UPDATE Accessories
                        SET material = @material,
                                fragility = @fragility
                        WHERE productID = @productID";

                    try
                    {
                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);
                        productCommand.Parameters.AddWithValue("@productName", product.ProductName);
                        productCommand.Parameters.AddWithValue("@dimensions", product.Dimensions);
                        productCommand.Parameters.AddWithValue("@price", product.Price);
                        productCommand.Parameters.AddWithValue("@originalPrice", product.Price);
                        productCommand.Parameters.AddWithValue("@description", product.Description);
                        productCommand.Parameters.AddWithValue("@stockAmount", product.StockAmount);
                        productCommand.Parameters.AddWithValue("@image", product.Image);
                        productCommand.Parameters.AddWithValue("@productID", product.ProductID);
                        productCommand.ExecuteNonQuery();

                        // Set up device update command
                        SqlCommand deviceCommand = new SqlCommand(DeviceQuery, connection, transaction);
                        deviceCommand.Parameters.AddWithValue("@material", ((Accessories)product).Material);
                        deviceCommand.Parameters.AddWithValue("@fragility", ((Accessories)product).Fragility);
                        deviceCommand.Parameters.AddWithValue("@productID", product.ProductID);
                        deviceCommand.ExecuteNonQuery();

                        // Commit transaction if successful
                        transaction.Commit();

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        Console.WriteLine($"Exception: {ex.Message}");
                        throw;
                    }
                }
            }
        }

        public ProductDetails GetDeviceDetails(int productID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT p.productName, p.dimensions, p.price, p.Image, p.description, d.screenSize, d.CPU, d.GPU, d.storage, d.RAM, p.stockAmount, p.productID
                             FROM Product p
                             INNER JOIN Device d ON p.productID = d.productID 
                             WHERE p.productID = @ProductID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductID", productID);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ProductDetails
                    {
                        productName = reader.GetString(0),
                        dimensions = reader.GetString(1),
                        price = reader.GetDecimal(2),
                        image = !reader.IsDBNull(3) ? reader.GetString(3) : null,
                        screenSize = reader.GetString(4),
                        CPU = reader.GetString(5),
                        GPU = reader.GetString(6),
                        storage = reader.GetString(7),
                        RAM = reader.GetString(8),
                        stockAmount = reader.GetInt32(9),
                        productID = reader.GetInt32(10)
                    };
                }
                else
                {
                    return null;
                }
            }
        }

        public ProductDetails GetDeviceDetails(string productName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT p.productName, p.dimensions, p.price, p.Image, p.description, d.screenSize, d.CPU, d.GPU, d.storage, d.RAM, p.stockAmount, p.productID
                             FROM Product p
                             INNER JOIN Device d ON p.productID = d.productID 
                             WHERE p.productName = @ProductName";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductName", productName);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ProductDetails
                    {
                        productName = reader.GetString(0),
                        dimensions = reader.GetString(1),
                        price = reader.GetDecimal(2),
                        image = !reader.IsDBNull(3) ? reader.GetString(3) : null,
                        description = reader.GetString(4),
                        screenSize = reader.GetString(5),
                        CPU = reader.GetString(6),
                        GPU = reader.GetString(7),
                        storage = reader.GetString(8),
                        RAM = reader.GetString(9),
                        stockAmount = reader.GetInt32(10),
                        productID = reader.GetInt32(11)
                    };
                }
                else
                {
                    return null;
                }
            }
        }

        public ProductDetails GetAccessoriesDetails(string productName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT p.productName, p.dimensions, p.price, p.Image, p.description, a.material, a.fragility, p.stockAmount, p.productID
                             FROM Product p
                             INNER JOIN Accessories a ON p.productID = a.productID 
                             WHERE p.productName = @ProductName";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductName", productName);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ProductDetails
                    {
                        productName = reader.GetString(0),
                        dimensions = reader.GetString(1),
                        price = reader.GetDecimal(2),
                        image = !reader.IsDBNull(3) ? reader.GetString(3) : null,
                        description = reader.GetString(4),
                        material = reader.GetString(5),
                        fragility = reader.GetString(6),
                        stockAmount = reader.GetInt32(7),
                        productID = reader.GetInt32(8)
                    };
                }
                else
                {
                    return null;
                }
            }
        }

        public DataRow GetDeviceById(int productID)
        {
            DataRow productDataRow = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT  
                        p.productName, 
                        p.dimensions, 
                        p.price,
                        p.description,
                        p.stockAmount, 
                        p.image,
                        d.screenSize,
                        d.resolution,
                        d.storage,
                        d.RAM,
                        d.CPU,
                        d.GPU
                    FROM 
                        Product p
                    JOIN 
                        [Device] d ON d.productID = p.productID
                    WHERE 
                        p.productID = @productID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@productID", productID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    // Retrieve the DataRow containing employee information
                    productDataRow = dataTable.Rows[0];
                }
            }

            return productDataRow;
        }

        public DataRow GetAccessoriesById(int productID)
        {
            DataRow productDataRow = null;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT  
                        p.productName, 
                        p.dimensions, 
                        p.price,
                        p.description,
                        p.stockAmount, 
                        p.image,
                        a.material,
                        a.fragility
                        
                    FROM 
                        Product p
                    JOIN 
                        [Accessories] a ON a.productID = p.productID
                    WHERE 
                        p.productID = @productID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@productID", productID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable dataTable = new DataTable();
                adapter.Fill(dataTable);

                if (dataTable.Rows.Count > 0)
                {
                    // Retrieve the DataRow containing employee information
                    productDataRow = dataTable.Rows[0];
                }
            }

            return productDataRow;
        }

        public int GetProductID(string productName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT productID FROM Product WHERE productName = @productName";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@productName", productName);

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    throw new ArgumentException("Invalid product name");
                }
            }
        }

        public void DecreaseStock(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateStockQuery = @"
                            UPDATE Product 
                            SET stockAmount = ISNULL(stockAmount, 0) - 1
                            WHERE productID = @ProductID AND stockAmount > 0";

                        using (SqlCommand command = new SqlCommand(updateStockQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ProductID", product.ProductID);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new InvalidOperationException("Product stock is insufficient.");
                            }
                        }

                        transaction.Commit();
                    }
                    catch (InvalidOperationException ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while updating the stock: " + ex.Message);
                    }
                }
            }
        }

        public void ReturnStock(Product product)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string updateStockQuery = @"
                            UPDATE Product 
                            SET stockAmount = ISNULL(stockAmount, 0) + 1
                            WHERE productID = @ProductID AND stockAmount > 0";

                        using (SqlCommand command = new SqlCommand(updateStockQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@ProductID", product.ProductID);

                            int rowsAffected = command.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                throw new InvalidOperationException("Product not found or could not update stock.");
                            }
                        }

                        transaction.Commit();
                    }
                    catch (InvalidOperationException ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while updating the stock: " + ex.Message);
                    }
                }
            }
        }

        public bool IsStockAvailable(int productID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string checkStockQuery = @"
                    SELECT CASE 
                        WHEN ISNULL(stockAmount, 0) > 0 THEN 1 
                        ELSE 0 
                    END AS IsStockAvailable
                    FROM Product
                    WHERE productID = @ProductID";

                using (SqlCommand command = new SqlCommand(checkStockQuery, connection))
                {
                    command.Parameters.AddWithValue("@ProductID", productID);

                    object result = command.ExecuteScalar();

                    if (result == null)
                    {
                        throw new Exception("Product not found.");
                    }

                    return Convert.ToInt32(result) == 1;
                }
            }
        }

        public Product GetProductByID(int productID)
        {

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string commandText = "SELECT productID, price, productType FROM [Product] WHERE productID = @productID";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@productID", productID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int productId = reader.GetInt32(0);
                            decimal price = reader.GetDecimal(1);
                            string productTypeString = reader.GetString(2);

                            // Convert the product type string to the ProductType enum
                            if (Enum.TryParse(productTypeString, out ProductType productType))
                            {
                                return new Product(productId, price, productType);
                            }
                            else
                            {
                                throw new Exception($"Invalid product type: {productTypeString}");
                            }
                        }
                    }
                }
            }

            return null;
        }

        public Product GetProductDetailsByID(int productID)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string commandText = "SELECT productID, productName, price, productType, image FROM [Product] WHERE productID = @productID";
                using (var command = new SqlCommand(commandText, connection))
                {
                    command.Parameters.AddWithValue("@productID", productID);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int productId = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            decimal price = reader.GetDecimal(2);
                            string productType = reader.GetString(3);
                            string image = !reader.IsDBNull(4) ? reader.GetString(4) : null;



                            return new Product(productId, productName, price, image);
                        }
                    }
                }
            }

            return null; // Return null if no product is found
        }



        public void UpdateProductPrice(int productID, decimal newPrice)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "UPDATE [Product] SET price = @price WHERE productID = @productID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@price", newPrice);
                command.Parameters.AddWithValue("@productID", productID);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public void ResetPriceToOriginal(int productID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    UPDATE Product 
                    SET price = originalPrice 
                    WHERE productID = @ProductID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ProductID", productID);

                command.ExecuteNonQuery();
            }
        }

        public List<Product> GetPurchasedProducts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var purchasedProducts = new List<Product>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                            SELECT p.productID, p.productName, p.image 
                            FROM [Product] p 
                            JOIN OrderItem od ON p.productID = od.productID 
                            JOIN [Order] o ON od.orderID = o.orderID 
                            WHERE o.status = @statusProcessed";

                        SqlCommand command = new SqlCommand(query, connection);
                        
                        command.Parameters.AddWithValue("@statusProcessed", StatusEnum.Finished.ToString());

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productID = reader.GetInt32(0);
                                string productName = reader.GetString(1);
                                string image = !reader.IsDBNull(2) ? reader.GetString(2) : null;


                                Product product = new Product(productID, productName, image);

                                purchasedProducts.Add(product);
                            }
                        }
                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return purchasedProducts;
                }
            }
        }


        public List<Product> GetRatedProducts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var ratedProducts = new List<Product>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                            SELECT p.productID, p.productName, r.rating
                            FROM [Product] p
                            JOIN Review r ON p.productID = r.productID";
                                
                        SqlCommand command = new SqlCommand(query, connection);
                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int productID = reader.GetInt32(0);
                                string productName = reader.GetString(1);
                                int rating = reader.GetInt32(2);
                                


                                Product product = new Product(productID, productName, rating);
                                ratedProducts.Add(product);

                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw; 
                    }

                    return ratedProducts;
                }
            }
        }

        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredDevices(string searchQuery,decimal? minPrice,decimal? maxPrice,string sortOrder, int pageSize, int currentPage)
        {
            List<Product> products = new List<Product>();
            int totalProducts = 0;

            // If no filters are applied, use GetAllDevices method
            if (string.IsNullOrWhiteSpace(searchQuery) && !minPrice.HasValue && !maxPrice.HasValue)
            {
                var allDevices = await GetAllDevices();
                totalProducts = allDevices.Count;
                return (allDevices.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList(), totalProducts); // Paginate
            }

            // SQL query for filtered products
            string query = @"
                SELECT p.productID, p.productName, p.dimensions, p.price, p.description, p.image, d.screenSize, d.storage, d.RAM, d.CPU, d.GPU 
                FROM Product p
                INNER JOIN Device d ON p.productID = d.productID
                WHERE (@SearchQuery IS NULL OR p.productName LIKE '%' + @SearchQuery + '%')
                  AND (@MinPrice IS NULL OR p.price >= @MinPrice)
                  AND (@MaxPrice IS NULL OR p.price <= @MaxPrice)
                ORDER BY 
                  CASE WHEN @SortOrder = 'price_asc' THEN p.price END ASC,
                  CASE WHEN @SortOrder = 'price_desc' THEN p.price END DESC,
                  CASE WHEN @SortOrder = 'name_asc' THEN p.productName END ASC,
                  CASE WHEN @SortOrder = 'name_desc' THEN p.productName END DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            ";

            string countQuery = @"
                SELECT COUNT(*)
                FROM Product p
                INNER JOIN Device d ON p.productID = d.productID
                WHERE (@SearchQuery IS NULL OR p.productName LIKE '%' + @SearchQuery + '%')
                  AND (@MinPrice IS NULL OR p.price >= @MinPrice)
                  AND (@MaxPrice IS NULL OR p.price <= @MaxPrice);
            ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Get total product count for pagination
                using (SqlCommand countCommand = new SqlCommand(countQuery, connection))
                {
                    countCommand.Parameters.AddWithValue("@SearchQuery", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery);
                    countCommand.Parameters.AddWithValue("@MinPrice", minPrice.HasValue ? minPrice.Value : (object)DBNull.Value);
                    countCommand.Parameters.AddWithValue("@MaxPrice", maxPrice.HasValue ? maxPrice.Value : (object)DBNull.Value);
                    totalProducts = (int)(await countCommand.ExecuteScalarAsync());
                }

                // Fetch filtered products
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SearchQuery", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery);
                    command.Parameters.AddWithValue("@MinPrice", minPrice.HasValue ? minPrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@MaxPrice", maxPrice.HasValue ? maxPrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@SortOrder", sortOrder ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Offset", (currentPage - 1) * pageSize);
                    command.Parameters.AddWithValue("@PageSize", pageSize);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int productID = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            string dimensions = reader.GetString(2);
                            decimal price = reader.GetDecimal(3);
                            string description = reader.GetString(4);
                            string image = !reader.IsDBNull(5) ? reader.GetString(5) : null;
                            string screenSize = reader.GetString(6);
                            string storage = reader.GetString(7);
                            string RAM = reader.GetString(8);
                            string CPU = reader.GetString(9);
                            string GPU = reader.GetString(10);

                            Product device = new Device(productID, productName, dimensions, price, description, image, screenSize, storage, RAM, CPU, GPU);
                            products.Add(device);
                        }
                    }
                }
            }

            return (products, totalProducts);
        }

        public async Task<(List<Product> Products, int TotalProducts)> GetAllFilteredAccessories(string searchQuery, decimal? minPrice, decimal? maxPrice, string sortOrder, int pageSize, int currentPage)
        {
            List<Product> products = new List<Product>();
            int totalProducts = 0;

            // If no filters are applied, use GetAllDevices method
            if (string.IsNullOrWhiteSpace(searchQuery) && !minPrice.HasValue && !maxPrice.HasValue)
            {
                var allAccessories = await GetAllAccessories();
                totalProducts = allAccessories.Count;
                return (allAccessories.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList(), totalProducts); // Paginate
            }

            // SQL query for filtered products
            string query = @"
                SELECT p.productID, p.productName, p.dimensions, p.price, p.description, p.image, a.material, a.fragility
                FROM Product p
                INNER JOIN Accessories a ON p.productID = a.productID
                WHERE (@SearchQuery IS NULL OR p.productName LIKE '%' + @SearchQuery + '%')
                  AND (@MinPrice IS NULL OR p.price >= @MinPrice)
                  AND (@MaxPrice IS NULL OR p.price <= @MaxPrice)
                ORDER BY 
                  CASE WHEN @SortOrder = 'price_asc' THEN p.price END ASC,
                  CASE WHEN @SortOrder = 'price_desc' THEN p.price END DESC,
                  CASE WHEN @SortOrder = 'name_asc' THEN p.productName END ASC,
                  CASE WHEN @SortOrder = 'name_desc' THEN p.productName END DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;
            ";

            string countQuery = @"
                SELECT COUNT(*)
                FROM Product p
                INNER JOIN Accessories a ON p.productID = a.productID
                WHERE (@SearchQuery IS NULL OR p.productName LIKE '%' + @SearchQuery + '%')
                  AND (@MinPrice IS NULL OR p.price >= @MinPrice)
                  AND (@MaxPrice IS NULL OR p.price <= @MaxPrice);
            ";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Get total product count for pagination
                using (SqlCommand countCommand = new SqlCommand(countQuery, connection))
                {
                    countCommand.Parameters.AddWithValue("@SearchQuery", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery);
                    countCommand.Parameters.AddWithValue("@MinPrice", minPrice.HasValue ? minPrice.Value : (object)DBNull.Value);
                    countCommand.Parameters.AddWithValue("@MaxPrice", maxPrice.HasValue ? maxPrice.Value : (object)DBNull.Value);
                    totalProducts = (int)(await countCommand.ExecuteScalarAsync());
                }

                // Fetch filtered products
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@SearchQuery", string.IsNullOrWhiteSpace(searchQuery) ? DBNull.Value : searchQuery);
                    command.Parameters.AddWithValue("@MinPrice", minPrice.HasValue ? minPrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@MaxPrice", maxPrice.HasValue ? maxPrice.Value : (object)DBNull.Value);
                    command.Parameters.AddWithValue("@SortOrder", sortOrder ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@Offset", (currentPage - 1) * pageSize);
                    command.Parameters.AddWithValue("@PageSize", pageSize);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int productID = reader.GetInt32(0);
                            string productName = reader.GetString(1);
                            string dimensions = reader.GetString(2);
                            decimal price = reader.GetDecimal(3);
                            string description = reader.GetString(4);
                            string image = !reader.IsDBNull(5) ? reader.GetString(5) : null;
                            string material = reader.GetString(6);
                            string fragility = reader.GetString(7);

                            Product accessories = new Accessories(productID, productName, dimensions, price, description, image, material, fragility);
                            products.Add(accessories);
                        }
                    }
                }
            }

            return (products, totalProducts);
        }

        public List<string> GetAllDeviceCPUs()
        {
            List<string> cpuList = new List<string>();

            string query = @"SELECT DISTINCT d.CPU
                     FROM Device d
                     INNER JOIN Product p ON p.productID = d.productID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                cpuList.Add(reader.GetString(0)); 
                            }
                        }
                    }
                }
            }
            return cpuList;
        }

        public List<string> GetAllDeviceGPUs()
        {
            List<string> gpuList = new List<string>();

            string query = @"SELECT DISTINCT d.GPU
                     FROM Device d
                     INNER JOIN Product p ON p.productID = d.productID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (!reader.IsDBNull(0))
                            {
                                gpuList.Add(reader.GetString(0));
                            }
                        }
                    }
                }
            }
            return gpuList;
        }

        public void UpdateDeviceCPUTable()
        {
            
            var cpuList = GetAllDeviceCPUs();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var cpu in cpuList)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM DeviceCPU WHERE cpu = @cpu";
                            using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                            {
                                checkCommand.Parameters.AddWithValue("@cpu", cpu);
                                int count = (int)checkCommand.ExecuteScalar();

                                
                                if (count == 0)
                                {
                                    string insertQuery = "INSERT INTO DeviceCPU (cpu) VALUES (@cpu)";
                                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                                    {
                                        insertCommand.Parameters.AddWithValue("@cpu", cpu);
                                        insertCommand.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        
                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        
                        transaction.Rollback();
                        throw; 
                    }
                }
            }
        }

        public void UpdateDeviceGPUTable()
        {

            var gpuList = GetAllDeviceGPUs();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (var gpu in gpuList)
                        {
                            string checkQuery = "SELECT COUNT(*) FROM DeviceGPU WHERE gpu = @gpu";
                            using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection, transaction))
                            {
                                checkCommand.Parameters.AddWithValue("@gpu", gpu);
                                int count = (int)checkCommand.ExecuteScalar();


                                if (count == 0)
                                {
                                    string insertQuery = "INSERT INTO DeviceGPU (gpu) VALUES (@gpu)";
                                    using (SqlCommand insertCommand = new SqlCommand(insertQuery, connection, transaction))
                                    {
                                        insertCommand.Parameters.AddWithValue("@gpu", gpu);
                                        insertCommand.ExecuteNonQuery();
                                    }
                                }
                            }
                        }


                        transaction.Commit();
                    }
                    catch (Exception)
                    {

                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public List<(int CPUID, string CPU)> GetDeviceCPUList()
        {
            List<(int CPUID, string CPU)> cpuList = new List<(int, string)>();

            string query = @"SELECT CPUID, CPU FROM DeviceCPU";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int cpuid = reader.GetInt32(0); 
                            string cpu = reader.GetString(1); 
                            cpuList.Add((cpuid, cpu));
                        }
                    }
                }
            }
            return cpuList;
        }

        public List<(int GPUID, string GPU)> GetDeviceGPUList()
        {
            List<(int GPUID, string GPU)> gpuList = new List<(int, string)>();

            string query = @"SELECT GPUID, GPU FROM DeviceGPU";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int gpuid = reader.GetInt32(0);
                            string gpu = reader.GetString(1);
                            gpuList.Add((gpuid, gpu));
                        }
                    }
                }
            }
            return gpuList;
        }

        public List<(int equivalentID, int equivalentCPUID, string CPU)> GetEquivalentCPUList(int CPUID)
        {
            List<(int equivalentID, int equivalentCPUID, string CPU)> cpuList = new List<(int, int, string)>();

            string query = @"
                SELECT e.equivalentID, e.equivalentCPUID, d.CPU
                FROM EquivalentCPU e
                INNER JOIN DeviceCPU d ON e.equivalentCPUID = d.CPUID
                WHERE e.CPUID = @CPUID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CPUID", CPUID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int equivalentID = reader.GetInt32(0);
                            int equivalentCPUID = reader.GetInt32(1);
                            string CPU = reader.GetString(2);
                            cpuList.Add((equivalentID, equivalentCPUID, CPU));
                        }
                    }
                }
            }

            return cpuList;
        }

        public List<(int equivalentID, int equivalentGPUID, string GPU)> GetEquivalentGPUList(int GPUID)
        {
            List<(int equivalentID, int equivalentGPUID, string GPU)> gpuList = new List<(int, int, string)>();

            string query = @"
                SELECT e.equivalentID, e.equivalentGPUID, d.GPU
                FROM EquivalentGPU e
                INNER JOIN DeviceGPU d ON e.equivalentGPUID = d.GPUID
                WHERE e.GPUID = @GPUID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GPUID", GPUID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int equivalentID = reader.GetInt32(0);
                            int equivalentGPUID = reader.GetInt32(1);
                            string GPU = reader.GetString(2);
                            gpuList.Add((equivalentID, equivalentGPUID, GPU));
                        }
                    }
                }
            }

            return gpuList;
        }

        public void AddEquivalentCPU(int CPUID, int equivalentCPUID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"INSERT INTO EquivalentCPU (CPUID, equivalentCPUID)
                        VALUES (@CPUID, @equivalentCPUID)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CPUID", CPUID);
                    command.Parameters.AddWithValue("@equivalentCPUID", equivalentCPUID);

                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while assigning: " + ex.Message, ex);
                }
            }
        }

        public void AddEquivalentGPU(int GPUID, int equivalentGPUID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"INSERT INTO EquivalentGPU (GPUID, equivalentGPUID)
                        VALUES (@GPUID, @equivalentGPUID)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@GPUID", GPUID);
                    command.Parameters.AddWithValue("@equivalentGPUID", equivalentGPUID);

                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while assigning: " + ex.Message, ex);
                }
            }
        }

        public DataTable GetCPUnameById(int CPUID)
        {
            DataTable cpuDataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT CPUID, CPU FROM DeviceCPU
                    WHERE CPUID = @CPUID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CPUID", CPUID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(cpuDataTable);
            }

            return cpuDataTable;
        }

        public DataTable GetGPUnameById(int GPUID)
        {
            DataTable gpuDataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT GPUID, GPU FROM DeviceGPU
                    WHERE GPUID = @GPUID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@GPUID", GPUID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(gpuDataTable);
            }

            return gpuDataTable;
        }

        public void RemoveEquivalentCPU(int equivalentID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"DELETE FROM EquivalentCPU WHERE equivalentID = @equivalentID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@equivalentID", equivalentID);

                command.ExecuteNonQuery();
            }
        }

        public void RemoveEquivalentGPU(int equivalentID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"DELETE FROM EquivalentGPU WHERE equivalentID = @equivalentID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@equivalentID", equivalentID);

                command.ExecuteNonQuery();
            }
        }

        public async Task<List<string>> GetEquivalentCPU(string CPU)
        {
            var equivalentCPUs = new List<string>();

            string query = @"
                SELECT d2.CPU
                FROM EquivalentCPU e
                INNER JOIN DeviceCPU d1 ON e.CPUID = d1.CPUID 
                INNER JOIN DeviceCPU d2 ON e.equivalentCPUID = d2.CPUID 
                WHERE d1.CPU = @CPU"; //d1 is the selected CPU, d2 is the equivalent CPU of d1

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@CPU", CPU);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            equivalentCPUs.Add(reader.GetString(0)); 
                        }
                    }
                }
            }

            return equivalentCPUs;
        }

        public async Task<List<string>> GetEquivalentGPU(string GPU)
        {
            var equivalentGPUs = new List<string>();

            string query = @"
                SELECT d2.GPU
                FROM EquivalentGPU e
                INNER JOIN DeviceGPU d1 ON e.GPUID = d1.GPUID 
                INNER JOIN DeviceGPU d2 ON e.equivalentGPUID = d2.GPUID 
                WHERE d1.GPU = @GPU"; //d1 is the selected GPU, d2 is the equivalent GPU of d1

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@GPU", GPU);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            equivalentGPUs.Add(reader.GetString(0));
                        }
                    }
                }
            }

            return equivalentGPUs;
        }

        public List<Product> SearchProducts(string searchName)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewProducts = new List<Product>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query =
                            "SELECT * from Product " +
                            "WHERE productName LIKE @searchName " +
                            "ORDER BY productID ";
                            

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@searchName", "%" + searchName + "%");

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var product = new Product(
                                    productID: Convert.ToInt32(reader["productID"]),
                                    productName: reader["productName"].ToString(),
                                    dimensions: reader["dimensions"].ToString(),
                                    price: Convert.ToDecimal(reader["price"]),
                                    originalPrice: Convert.ToDecimal(reader["price"]),
                                    productType: (ProductType)Enum.Parse(typeof(ProductType), reader["productType"].ToString()),
                                    image: reader.IsDBNull(5) ? null : reader["image"].ToString());


                                viewProducts.Add(product);
                            }
                        }


                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return viewProducts;
                }
            }
        }




    }
}
