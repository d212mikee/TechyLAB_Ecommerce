using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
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
    }
}
