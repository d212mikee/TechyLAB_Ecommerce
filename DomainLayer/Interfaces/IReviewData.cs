using DomainLayer.ClassModels;
using DomainLayer.Objects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Interfaces
{
    public interface IReviewData
    {
        void AddReview(Review review);
        List<ReviewDetails> GetReviewsByProductID(int productID);
        List<Review> GetAllReviews();
        void RemoveReview(int reviewID);

    }
}
