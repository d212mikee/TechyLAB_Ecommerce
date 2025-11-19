using DomainLayer;
using DomainLayer.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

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
                string query = "SELECT COUNT(*) FROM Users WHERE userName = @UserName AND password = @Password";

                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Username", person.UserName);
                    command.Parameters.AddWithValue("@Password", person.Password);

                    int count = (int)await command.ExecuteScalarAsync();
                    return count == 1;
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


    }
}
