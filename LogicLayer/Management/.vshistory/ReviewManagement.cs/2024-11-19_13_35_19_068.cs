using DomainLayer.Interfaces;
using DomainLayer.Objects;
using LogicLayer.ManagementInterfaces;
using System;
using System.Collections.Generic;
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
            Review reviews = new Review(review, rating, productID, userID);
            reviewData.AddReview(reviews);
        }
    }
}
