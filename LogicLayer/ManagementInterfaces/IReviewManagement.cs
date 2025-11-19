using DomainLayer.ClassModels;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LogicLayer.ManagementInterfaces
{
    public interface IReviewManagement
    {
        void AddReview(string review, int rating, int productID, int userID);
        List<ReviewDetails> GetReviewsByProductID(int productID);
        List<Review> GetAllReviews();
        void RemoveReview(int reviewID);
    }
}
