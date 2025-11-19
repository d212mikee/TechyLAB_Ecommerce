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
using LogicLayer.PasswordManagement;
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

                string query = "SELECT passwordSalt, passwordHash FROM Users WHERE userName = @UserName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", person.UserName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            string storedSalt = reader.GetString(0);
                            string storedHash = reader.GetString(1);

                            // Verify the password
                            return PasswordUtility.VerifyPassword(person.Password, storedSalt, storedHash);
                        }
                        else
                        {
                            
                            return false;
                        }
                    }
                }
            }
        }

        public async Task<int?> AuthenticateAndGetUserID(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();

                // Check user credentials
                string query = "SELECT passwordSalt, passwordHash, userID FROM Users WHERE userName = @UserName";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@UserName", person.UserName);

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            string storedSalt = reader.GetString(0);
                            string storedHash = reader.GetString(1);
                            int userID = reader.GetInt32(2); // Assuming userID is stored in the third column

                            // Verify password
                            bool isPasswordValid = PasswordUtility.VerifyPassword(person.Password, storedSalt, storedHash);
                            if (isPasswordValid)
                            {
                                return userID; // Return the user ID if authenticated
                            }
                            else
                            {
                                return null; // Invalid password, return null
                            }
                        }
                        else
                        {
                            return null; // User not found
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
                    command.Parameters.AddWithValue("@Role", person.Role.ToString());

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

        public bool LoggedInEmployee(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT COUNT(*)
                         FROM Users 
                         WHERE userID = @userID AND role = 'Employee'";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@userID", person.UserID);

                    int count = (int)command.ExecuteScalar();
                    return count > 0; // True if the user exists with the role 'Employee'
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
                        productCommand.Parameters.AddWithValue("@userID", shipping.UserID);
                        productCommand.ExecuteNonQuery();


                       
                        transaction.Commit();

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while adding the address: " + ex.Message);
                    }
                }
            }
        }

        public UserRegister GetUserDetails(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"SELECT u.userName, u.firstName, u.lastName, u.password, u.email, u.phoneNumber
                             FROM Users u
                             WHERE u.userID = @UserID";


                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", person.UserID);

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    return new UserRegister
                    {
                        UserName = reader.GetString(0),
                        FirstName = reader.GetString(1),
                        LastName = reader.GetString(2),
                        Password = reader.GetString(3),
                        Email = reader.GetString(4),
                        PhoneNumber = reader.GetInt32(5) 
                    };
                }
                else
                {
                    return null;
                }
            }
        }

        public void UpdatePersonalDetails(Person person)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    string ShippingQuery = @"
                    UPDATE [Users]
                        SET userName = @userName,
                            firstName = @firstName,
                            lastName = @lastName,
                            password = @password,
                            email = @email
                        WHERE userID = @userID";

                    try
                    {
                        SqlCommand productCommand = new SqlCommand(ShippingQuery, connection, transaction);
                        productCommand.Parameters.AddWithValue("@userName", person.UserName);
                        productCommand.Parameters.AddWithValue("@firstName", person.FirstName);
                        productCommand.Parameters.AddWithValue("@lastName", person.LastName);
                        productCommand.Parameters.AddWithValue("@password", person.Password);
                        productCommand.Parameters.AddWithValue("@email", person.Email);
                        productCommand.Parameters.AddWithValue("@userID", person.UserID);
                        productCommand.ExecuteNonQuery();



                        transaction.Commit();

                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        throw new Exception("An error occurred while adding the address: " + ex.Message);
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
                        string ProductQuery = @"INSERT INTO [Shipping] (userID, address, city, zipcode, country, phoneNumber)
                                              OUTPUT INSERTED.shippingID
                                              VALUES (@userID, @address, @city, @zipcode, @country, @phoneNumber)";

                        SqlCommand productCommand = new SqlCommand(ProductQuery, connection, transaction);

                        productCommand.Parameters.AddWithValue("@userID", shipping.UserID);
                        productCommand.Parameters.AddWithValue("@address", shipping.Address);
                        productCommand.Parameters.AddWithValue("@city", shipping.City);
                        productCommand.Parameters.AddWithValue("@zipcode", shipping.Zipcode);
                        productCommand.Parameters.AddWithValue("@country", shipping.Country);
                        productCommand.Parameters.AddWithValue("@phoneNumber", shipping.PhoneNumber);


                        productCommand.ExecuteNonQuery();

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
