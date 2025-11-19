using DomainLayer.ClassModels;
using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.Management
{
    public class ReviewManagement : IReviewManagement
    {
        private readonly IReviewData reviewData;
        public ReviewManagement(IReviewData reviewData)
        {
            this.reviewData = reviewData;
        }

        public void AddReview(string review, int rating, int productID, int userID)
        {
            if (string.IsNullOrWhiteSpace(review) || review.Length < 6)
            {
                throw new ArgumentException("Review must be at least 6 characters long.");
            }
            if (rating <= 0)
            {
                throw new ArgumentException("Rating must be entered");
            }
            DateTime reviewDate = DateTime.Now;

            Review reviews = new Review(review, rating, productID, userID, reviewDate);
            reviewData.AddReview(reviews);
        }
        
        public List<ReviewDetails> GetReviewsByProductID(int productID)
        {
            return reviewData.GetReviewsByProductID(productID);
        }

        public List<Review> GetAllReviews()
        {
            return reviewData.GetAllReviews();
        }

        public void RemoveReview(int reviewID)
        {
            reviewData.RemoveReview(reviewID);
        }
    }
}
