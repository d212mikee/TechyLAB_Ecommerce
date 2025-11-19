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

                string query = @"INSERT INTO Review (review, rating, productID, userID, reviewDate)
                    VALUES (@review, @rating, @productID, @userID, @reviewDate)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@review", review.Reviews);
                command.Parameters.AddWithValue("@rating", review.Rating);
                command.Parameters.AddWithValue("@productID", review.ProductID);
                command.Parameters.AddWithValue("@userID", review.UserID);
                command.Parameters.AddWithValue("@userID", review.UserID);
                command.Parameters.AddWithValue("@reviewDate", review.ReviewDate);
                command.ExecuteNonQuery();
            }
        }

    }
}
