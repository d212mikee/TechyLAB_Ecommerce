using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using System.Data.SqlClient;

namespace DataAccess.Respositories
{
    public class ReviewDAL : IReviewData
    {
        private readonly string connectionString;

        public ReviewDAL(IConfiguration configuration)
        {
            connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public void AddReview(Review review)
        {
            //int reviewID = GetNextReviewID();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"INSERT INTO Review (review, rating, productID, userID)
                    VALUES (@review, @rating, @productID, @userID)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@review", review);
                command.Parameters.AddWithValue("@rating", rating);
                command.Parameters.AddWithValue("@productID", productID);
                command.Parameters.AddWithValue("@userID", userID);
                command.ExecuteNonQuery();
            }
        }

    }
}
