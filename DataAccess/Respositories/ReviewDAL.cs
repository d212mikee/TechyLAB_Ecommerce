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
using DomainLayer.ClassModels;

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
                command.Parameters.AddWithValue("@reviewDate", review.ReviewDate);
                command.ExecuteNonQuery();
            }
        }

        public List<ReviewDetails> GetReviewsByProductID(int productID)
        {
            var reviews = new List<ReviewDetails>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"SELECT r.review, r.rating, u.userName 
                                 FROM Review r
                                 JOIN Users u ON r.userID = u.userID
                                 WHERE r.productID = @productID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@productID", productID);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var reviewDetails = new ReviewDetails
                        {
                            review = reader["review"].ToString(),
                            rating = Convert.ToInt32(reader["rating"]),
                            userName = reader["userName"].ToString()
                        };
                        reviews.Add(reviewDetails);
                    }
                }
            }
            return reviews;
        }

        public List<Review> GetAllReviews()
        {
            var viewReviews = new List<Review>();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = "SELECT r.reviewID, r.review, r.rating, r.reviewDate, r.userID, r.productID, p.productName " +
                    "FROM Review r JOIN Product p ON r.productID = p.productID";
                SqlCommand command = new SqlCommand(query, connection);

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var review = new Review(
                            reviewID: Convert.ToInt32(reader["reviewID"]),
                            review: reader["review"].ToString(),
                            rating: Convert.ToInt32(reader["rating"]),
                            reviewDate: Convert.ToDateTime(reader["reviewDate"]),
                            userID: Convert.ToInt32(reader["userID"]),
                            productID: Convert.ToInt32(reader["productID"]),
                            productName: reader["productName"].ToString());

                        viewReviews.Add(review);
                    }
                }
            }
            return viewReviews;
        }

        public void RemoveReview(int reviewID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                string query = @"DELETE FROM Review WHERE reviewID = @reviewID";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@reviewID", reviewID);

                command.ExecuteNonQuery();
            }
        }

    }
}
