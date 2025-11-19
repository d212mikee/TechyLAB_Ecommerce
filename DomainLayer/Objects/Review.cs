using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Objects
{
    public class Review
    {
        private int reviewID;
        private string review;
        private int rating;
        private int productID;
        private int userID;
        private DateTime reviewDate;
        private string productName;

        public Review(string review, int rating, int productID, int userID, DateTime reviewDate)
        {
            this.review = review;
            this.rating = rating;
            this.productID = productID;
            this.userID = userID;
            this.reviewDate = reviewDate;
        }

        public Review(int reviewID, string review, int rating, DateTime reviewDate, int userID,  int productID, string productName)
        {
            this.reviewID = reviewID;
            this.review = review;
            this.rating = rating;
            this.productID = productID;
            this.userID = userID;
            this.reviewDate = reviewDate;
            this.productName = productName;
        }

        public int ReviewID
        { get { return reviewID; } }
        public string Reviews
        { get { return review; } }
        public int Rating
        { get { return rating; } }
        public int ProductID
        { get { return productID; } }
        public int UserID
        { get { return userID; } }
        public DateTime ReviewDate
        { get { return reviewDate; } }

        public string ProductName
        { get { return productName; } }

    }
}
