using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer;
using Microsoft.Extensions.Configuration;

namespace DataAccess.Respositories
{
    public class OrderDAL : IOrderData
    {
        private readonly string connectionString;

        public OrderDAL(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AddToCart(Order order, int productID) 
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    int orderID = GetExistingOrderID(order.UserID, connection, transaction);
                    if (orderID == 0)
                    {
                        // Insert new order if no existing order is found
                        string insertOrderQuery = "INSERT INTO [Order] (userID, status) OUTPUT INSERTED.orderID VALUES (@userID, @status)";
                        using (SqlCommand orderCommand = new SqlCommand(insertOrderQuery, connection, transaction))
                        {
                            orderCommand.Parameters.AddWithValue("@userID", order.UserID);
                            orderCommand.Parameters.AddWithValue("@status", order.Status.ToString());

                            orderID = (int)orderCommand.ExecuteScalar();
                        }
                    }
                    OrderItem orderItem = new OrderItem(orderID, productID);

                    // Insert order details
                    string insertOrderDetailsQuery = "INSERT INTO [OrderItem] (orderID, productID) VALUES (@orderID, @productID)";
                    using (SqlCommand detailCommand = new SqlCommand(insertOrderDetailsQuery, connection, transaction))
                    {
                        detailCommand.Parameters.AddWithValue("@orderID", orderItem.OrderID);
                        detailCommand.Parameters.AddWithValue("@productID", orderItem.ProductID);
                        detailCommand.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    //CalculateTotalPrice(orderID);


                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        private int GetExistingOrderID(int userID, SqlConnection connection, SqlTransaction transaction)
        {
            string query = @"SELECT TOP 1 orderID
                     FROM [Order]
                     WHERE userID = @userID AND status = @statusProgress";

            using (SqlCommand command = new SqlCommand(query, connection, transaction))
            {
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@statusProgress", StatusEnum.Progress.ToString());

                if (transaction != null)
                {
                    command.Transaction = transaction;
                }

                object result = command.ExecuteScalar();
                if (result != null)
                {
                    return (int)result;
                }
            }
            return 0;
        }

        public List<OrderList> GetOrderByUserID(Person user)
        {
            var orderList = new List<OrderList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT o.userID, o.orderID, od.productID, p.productName, p.price
                                 FROM [Order] o
                                 JOIN OrderItem od ON o.orderID = od.orderID
                                 JOIN Product p ON od.productID = p.productID
                                 WHERE o.userID = @userID AND o.status = @statusProgress";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", user.UserID);
                command.Parameters.AddWithValue("@statusProgress", StatusEnum.Progress.ToString());


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderDetails = new OrderList
                        {
                            userID = Convert.ToInt32(reader["userID"]),
                            orderID = Convert.ToInt32(reader["orderID"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = reader["productName"].ToString(),
                            price = Convert.ToDecimal(reader["price"])
                        };
                        orderList.Add(orderDetails);
                    }
                }
            }
            return orderList;
        }

        public int GetActiveOrderID(int userID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT TOP 1 orderID FROM [Order] WHERE userID = @userID AND status = @statusProgress";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@statusProgress", StatusEnum.Progress.ToString());

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    return 0;
                }
            }
        }

        public void OrderCheckout(Order order)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open(); 
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
 
                        string combinedUpdateQuery = @"
                            UPDATE [Order]
                            SET orderDate = @orderDate,
                                totalPrice = @totalPrice,
                                status = @status
                            WHERE orderID = @orderID";  

                        using (SqlCommand command = new SqlCommand(combinedUpdateQuery, connection, transaction))
                        {
                            command.Parameters.AddWithValue("@orderDate", order.OrderDate);  
                            command.Parameters.AddWithValue("@totalPrice", order.TotalPrice);  
                            command.Parameters.AddWithValue("@status", StatusEnum.Processed.ToString());  
                            command.Parameters.AddWithValue("@orderID", order.OrderID);  

                            command.ExecuteNonQuery();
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

        public List<Order> GetProccessedOrders()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewOrders = new List<Order>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = "SELECT orderID, userID, orderDate, status, totalPrice FROM [Order] WHERE status = @statusProccessed";

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@statusProccessed", StatusEnum.Processed.ToString());

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var order = new Order(
                                    orderID: Convert.ToInt32(reader["orderID"]),
                                    userID: Convert.ToInt32(reader["userID"]),
                                    orderDate: Convert.ToDateTime(reader["orderDate"]),
                                    status: (StatusEnum)Enum.Parse(typeof(StatusEnum), reader["status"].ToString()),
                                    totalPrice: Convert.ToDecimal(reader["totalPrice"]));

                                viewOrders.Add(order);
                            }
                        }


                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return viewOrders;
                }
            }
        }

        public DataTable GetOrderDetailsById(int orderID)
        {
            DataTable orderDataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                    SELECT   
                        oi.orderItemID,
                        oi.productID, 
                        p.productName,
                        p.price,
                
                        u.userName, 
                        s.address,
                        s.city,
                        s.zipcode,
                        s.country,
                        s.phoneNumber
                    FROM 
                        OrderItem oi
                    JOIN 
                        [Product] p ON oi.productID = p.productID
                    JOIN 
                        [Order] o ON oi.orderID = o.orderID
                    JOIN 
                        Users u ON o.userID = u.userID
                    JOIN 
                        Shipping s ON u.userID = s.userID
                    WHERE 
                        o.orderID = @orderID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@orderID", orderID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                adapter.Fill(orderDataTable);
            }

            return orderDataTable;
        }

        public void DispatchOrder(Order order)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Update the status in the Orders table 
                string updateStatusQuery = "UPDATE [Order] SET status = @status WHERE orderID = @orderID";

                using (SqlCommand command = new SqlCommand(updateStatusQuery, connection))
                {
                    command.Parameters.AddWithValue("@status", order.Status.ToString());
                    command.Parameters.AddWithValue("@orderID", order.UserID);
                    command.ExecuteNonQuery();
                }
            }

        }

        public List<Order> GetDispatchedOrders()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewOrders = new List<Order>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = "SELECT orderID, userID, orderDate, status, totalPrice FROM [Order] WHERE status = @statusDelivery";

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@statusDelivery", StatusEnum.OnDelivery.ToString());

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var order = new Order(
                                    orderID: Convert.ToInt32(reader["orderID"]),
                                    userID: Convert.ToInt32(reader["userID"]),
                                    orderDate: Convert.ToDateTime(reader["orderDate"]),
                                    status: (StatusEnum)Enum.Parse(typeof(StatusEnum), reader["status"].ToString()),
                                    totalPrice: Convert.ToDecimal(reader["totalPrice"]));

                                viewOrders.Add(order);
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return viewOrders;
                }
            }
        }

        public void FinishOrder(Order order)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Update the status in the Orders table 
                string updateStatusQuery = "UPDATE [Order] SET status = @status WHERE orderID = @orderID";

                using (SqlCommand command = new SqlCommand(updateStatusQuery, connection))
                {
                    command.Parameters.AddWithValue("@status", order.Status.ToString());
                    command.Parameters.AddWithValue("@orderID", order.UserID);
                    command.ExecuteNonQuery();
                }
            }

        }

        public List<Order> GetOrderHistory()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                var viewOrders = new List<Order>();

                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string query = "SELECT orderID, userID, orderDate, status, totalPrice FROM [Order] WHERE status = @statusDelivery";

                        SqlCommand command = new SqlCommand(query, connection);
                        command.Parameters.AddWithValue("@statusDelivery", StatusEnum.Finished.ToString());

                        command.Transaction = transaction;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                var order = new Order(
                                    orderID: Convert.ToInt32(reader["orderID"]),
                                    userID: Convert.ToInt32(reader["userID"]),
                                    orderDate: Convert.ToDateTime(reader["orderDate"]),
                                    status: (StatusEnum)Enum.Parse(typeof(StatusEnum), reader["status"].ToString()),
                                    totalPrice: Convert.ToDecimal(reader["totalPrice"]));

                                viewOrders.Add(order);
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {

                        transaction.Rollback();
                        throw;
                    }

                    return viewOrders;
                }
            }
        }
        
        public List<OrderList> GetOrderHistoryByUserID(Person user)
        {
            var orderList = new List<OrderList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT o.orderID, od.productID, p.productName, p.price
                                 FROM [Order] o
                                 JOIN OrderItem od ON o.orderID = od.orderID
                                 JOIN Product p ON od.productID = p.productID
                                 WHERE o.userID = @userID AND o.status = @statusProgress";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", user.UserID);
                command.Parameters.AddWithValue("@statusProgress", StatusEnum.Finished.ToString());


                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderDetails = new OrderList
                        {
                            
                            orderID = Convert.ToInt32(reader["orderID"]),
                            //OrderDate = Convert.ToDateTime(reader["date"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = Convert.ToString(reader["productName"]),
                            price = Convert.ToDecimal(reader["price"])
                        };
                        orderList.Add(orderDetails);
                    }
                } 
            }
            var list = orderList.Count; //debugging
            return orderList;
        }

        public void RemoveFromCart(int orderID, int productID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        string deleteQuery = @"
                            DELETE FROM OrderItem
                            WHERE orderItemID = (
                                SELECT TOP 1 oi.orderItemID
                                FROM OrderItem oi
                                INNER JOIN [Order] o ON oi.OrderID = o.OrderID
                                WHERE oi.productID = @ProductID 
                                  AND oi.orderID = @OrderID 
                                  AND o.status = @Status)";

                        using (SqlCommand productCommand = new SqlCommand(deleteQuery, connection, transaction))
                        {
                            productCommand.Parameters.AddWithValue("@ProductID", productID);
                            productCommand.Parameters.AddWithValue("@OrderID", orderID);
                            productCommand.Parameters.AddWithValue("@Status", StatusEnum.Progress.ToString()); 

                            int rowsAffected = productCommand.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                Console.WriteLine("No matching record found to delete.");
                            }
                        }

                        string checkRemainingItemsQuery = @"SELECT COUNT(*) FROM OrderItem WHERE orderID = @orderID";

                        using (SqlCommand checkCommand = new SqlCommand(checkRemainingItemsQuery, connection, transaction))
                        {
                            checkCommand.Parameters.AddWithValue("@OrderID", orderID);

                            int remainingItemsCount = (int)checkCommand.ExecuteScalar();

                            if (remainingItemsCount == 0)
                            {
                                
                                string deleteOrderQuery = @"
                                    DELETE FROM [Order]
                                    WHERE OrderID = @OrderID";

                                using (SqlCommand deleteOrderCommand = new SqlCommand(deleteOrderQuery, connection, transaction))
                                {
                                    deleteOrderCommand.Parameters.AddWithValue("@OrderID", orderID);
                                    deleteOrderCommand.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while removing: " + ex.Message);
                    }
                }
            }
        }

        public List<OrderList> GetProcessedOrdersByUserID(int userID) 
        {
            var order = new List<OrderList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT o.orderID, o.userID, o.totalPrice, od.productID, p.productName, p.price, o.orderDate, o.status
                                 FROM [Order] o
                                 JOIN OrderItem od ON o.orderID = od.orderID
                                 JOIN Product p ON od.productID = p.productID
                                 WHERE o.userID = @userID AND o.status = @status";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@status", StatusEnum.Processed.ToString());

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderDetails = new OrderList
                        {
                            orderID = Convert.ToInt32(reader["orderID"]),
                            userID = Convert.ToInt32(reader["userID"]),
                            totalPrice = Convert.ToDecimal(reader["totalPrice"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = reader["productName"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            OrderDate = Convert.ToDateTime(reader["orderDate"]),
                            status = Enum.Parse<StatusEnum>(reader["status"].ToString())
                        };
                        order.Add(orderDetails);
                    }
                }
            }
            return order;
        }

        public List<OrderList> GetDeliveryOrdersByUserID(int userID)
        {
            var order = new List<OrderList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT o.orderID, o.userID, o.totalPrice, od.productID, p.productName, p.price, o.orderDate, o.status
                                 FROM [Order] o
                                 JOIN OrderItem od ON o.orderID = od.orderID
                                 JOIN Product p ON od.productID = p.productID
                                 WHERE o.userID = @userID AND o.status = @status";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@status", StatusEnum.OnDelivery.ToString());

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderDetails = new OrderList
                        {
                            orderID = Convert.ToInt32(reader["orderID"]),
                            userID = Convert.ToInt32(reader["userID"]),
                            totalPrice = Convert.ToDecimal(reader["totalPrice"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = reader["productName"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            OrderDate = Convert.ToDateTime(reader["orderDate"]),
                            status = Enum.Parse<StatusEnum>(reader["status"].ToString())
                        };
                        order.Add(orderDetails);
                    }
                }
            }
            return order;
        }

        public List<OrderList> GetFinishedOrdersByUserID(int userID)
        {
            var order = new List<OrderList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT o.orderID, o.userID, o.totalPrice, od.productID, p.productName, p.price, o.orderDate, o.status
                                 FROM [Order] o
                                 JOIN OrderItem od ON o.orderID = od.orderID
                                 JOIN Product p ON od.productID = p.productID
                                 WHERE o.userID = @userID AND o.status = @status";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);
                command.Parameters.AddWithValue("@status", StatusEnum.Finished.ToString());

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var orderDetails = new OrderList
                        {
                            orderID = Convert.ToInt32(reader["orderID"]),
                            userID = Convert.ToInt32(reader["userID"]),
                            totalPrice = Convert.ToDecimal(reader["totalPrice"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = reader["productName"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            OrderDate = Convert.ToDateTime(reader["orderDate"]),
                            status = Enum.Parse<StatusEnum>(reader["status"].ToString())
                        };
                        order.Add(orderDetails);
                    }
                }
            }
            return order;
        }

        public void AddWishlist(Wishlist wishlist)
        {
            //int reviewID = GetNextReviewID();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Wishlist (userID, productID)
                    VALUES (@userID, @productID)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", wishlist.UserID);
                command.Parameters.AddWithValue("@productID", wishlist.ProductID);
                
                command.ExecuteNonQuery();
            }
        }

        public void RemoveWishlist(int wishlistID, int userID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"DELETE FROM Wishlist WHERE wishlistID = @wishlistID AND userID = @userID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@wishlistID", wishlistID);
                command.Parameters.AddWithValue("@userID", userID);

                command.ExecuteNonQuery();
            }
        }

        public List<WishList> GetWishlistByUserID(int userID)
        {
            var wishList = new List<WishList>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"
                SELECT 
                    w.wishlistID, 
                    w.userID, 
                    w.productID, 
                    p.productName, 
                    p.price,
                    d.CPU, 
                    d.GPU, 
                    d.resolution,
                    a.material
                FROM [Wishlist] w
                JOIN Product p ON w.productID = p.productID
                LEFT JOIN Device d ON p.productID = d.productID AND p.productType = 0
                LEFT JOIN Accessories a ON p.productID = a.productID AND p.productType = 1
                WHERE w.userID = @userID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userID", userID);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var wishListDetails = new WishList
                        {
                            wishlistID = Convert.ToInt32(reader["wishlistID"]),
                            userID = Convert.ToInt32(reader["userID"]),
                            productID = Convert.ToInt32(reader["productID"]),
                            productName = reader["productName"].ToString(),
                            price = Convert.ToDecimal(reader["price"]),
                            CPU = reader["CPU"] as string, // Null-safe assignment
                            GPU = reader["GPU"] as string,
                            resolution = reader["resolution"] as string,
                            material = reader["material"] as string
                        };

                        wishList.Add(wishListDetails);
                    }
                }
            }

            return wishList;
        }

        public async Task<List<Product>> GetProductsByOrderID(int orderID)
        {
            var products = new List<Product>();

            // SQL query to get the product details by orderID
            string query = @"
                SELECT p.productID, p.price, p.productType
                FROM Product p
                JOIN OrderItem oi ON p.productID = oi.ProductID
                WHERE oi.orderID = @orderID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    // Add the OrderID parameter to the SQL query
                    command.Parameters.AddWithValue("@orderID", orderID);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            // Create a product object and populate it with data from the reader
                            var product = new Product(
                                reader.GetInt32(0),
                                reader.GetDecimal(1),
                                Enum.TryParse(reader.GetString(2), out ProductType productType) ? productType : default(ProductType)
);

                            products.Add(product);
                        }
                    }
                }
            }

            return products;
        }



    }
}
