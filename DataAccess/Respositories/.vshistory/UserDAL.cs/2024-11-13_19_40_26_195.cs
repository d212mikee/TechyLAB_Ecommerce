using DomainLayer;
using DomainLayer.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Security.Cryptography;
using System.Threading.Tasks;
using System.Transactions;
using LogicLayer;
using DomainLayer.ClassModels;
using DomainLayer.Enums;
using DomainLayer;
using DomainLayer.Objects;

namespace DataAccess.Respositories
{
    public class UserDAL : IUserData
    {
        private readonly string connectionString;

        public UserDAL(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> AuthenticateUser(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Retrieve salt and hashed password from the database
                string query = "SELECT passwordSalt, passwordHash FROM Users WHERE userName = @UserName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", person.UserName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            string storedSalt = reader.GetString(0); // PasswordSalt
                            string storedHashedPassword = reader.GetString(1); // PasswordHash

                            // Rehash the input password with the stored salt
                            using (var sha256 = SHA256.Create())
                            {
                                byte[] passwordBytes = Encoding.UTF8.GetBytes(person.Password + storedSalt);
                                byte[] computedHashBytes = sha256.ComputeHash(passwordBytes);
                                string computedHash = Convert.ToBase64String(computedHashBytes);

                                // Compare computed hash with stored hash
                                return computedHash == storedHashedPassword;
                            }
                        }
                        else
                        {
                            // User not found
                            return false;
                        }
                    }
                }
            }
        }

        public void AddUser(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"INSERT INTO Users (userName, firstName, lastName, passwordSalt, passwordHash, email, phoneNumber, role)
                        VALUES (@UserName, @FirstName, @LastName, @PasswordSalt, @PasswordHash, @Email, @PhoneNumber, @Role)";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@UserName", person.UserName);
                    command.Parameters.AddWithValue("@FirstName", person.FirstName);
                    command.Parameters.AddWithValue("@LastName", person.LastName);
                    command.Parameters.AddWithValue("@PasswordSalt", person.PasswordSalt);
                    command.Parameters.AddWithValue("@PasswordHash", person.PasswordHash);
                    command.Parameters.AddWithValue("@Email", person.Email);
                    command.Parameters.AddWithValue("@PhoneNumber", person.PhoneNumber);
                    command.Parameters.AddWithValue("@Role", PersonEnum.User.ToString());

                    command.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    throw new Exception("An error occurred while adding the user: " + ex.Message, ex);
                }
            }
        }

        public int GetUserID(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT userID FROM Users WHERE userName = @userName";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@userName", person.UserName);

                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    return Convert.ToInt32(result);
                }
                else
                {
                    throw new ArgumentException("Invalid user name");
                }
            }
        }

        public bool UserHaveAddress(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT COUNT(1)
                         FROM Shipping 
                         WHERE userID = @userID";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userID", person.UserID);

                    int address = (int)command.ExecuteScalar();
                    return address > 0;
                }
            }
        }

        public ShippingDetails GetShippingDetails(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT s.phoneNumber, s.address, s.city, s.zipcode, s.country
                             FROM Shipping s
                             WHERE s.userID = @UserID";


                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", person.UserID);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new ShippingDetails
                    {
                        phoneNumber = reader.GetInt32(0),
                        address = reader.GetString(1),
                        city = reader.GetString(2),
                        zipcode = reader.GetString(3),
                        country = (CountryList)Enum.Parse(typeof(CountryList), reader["country"].ToString())
                    
                    };
                }
                else
                {
                    return null;
                }
            }
        }

        public void UpdateAddress(Shipping shipping)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    string ShippingQuery = @"
                    UPDATE [Shipping]
                        SET address = @address,
                            city = @city,
                            zipcode = @zipcode,
                            country = @country,
                            phoneNumber = @phoneNumber
                        WHERE userID = @userID";

                    try
                    {
                        SqlCommand productCommand = new SqlCommand(ShippingQuery, connection, transaction);
                        productCommand.Parameters.AddWithValue("@address", shipping.Address);
                        productCommand.Parameters.AddWithValue("@city", shipping.City);
                        productCommand.Parameters.AddWithValue("@zipcode", shipping.Zipcode);
                        productCommand.Parameters.AddWithValue("@country", shipping.Country);
                        productCommand.Parameters.AddWithValue("@phoneNumber", shipping.PhoneNumber);
                        productCommand.ExecuteNonQuery();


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

        public void AddAddress(Shipping shipping)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {

                    try
                    {

                        string ProductQuery = @"INSERT INTO Address (userID, address, city, zipcode, country, phoneNumber)
                                              OUTPUT INSERTED.shippingID
                                              VALUES (@userID, @address, @city, @zipcode, @country, @phoneNumber)";

                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);

                        productCommand.Parameters.AddWithValue("@ProductName", device.ProductName);
                        productCommand.Parameters.AddWithValue("@Dimensions", device.Dimensions);
                        productCommand.Parameters.AddWithValue("@Price", device.Price);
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
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while adding the device: " + ex.Message);
                    }
                }
            }
        }


    }
}
