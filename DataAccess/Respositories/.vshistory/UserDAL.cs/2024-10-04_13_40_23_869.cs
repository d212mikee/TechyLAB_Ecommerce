using DomainLayer;
using DomainLayer.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Respositories
{
    public class UserDAL : IuserData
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


    }
}
