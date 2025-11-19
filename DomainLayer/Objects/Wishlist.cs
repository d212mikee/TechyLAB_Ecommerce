using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Objects
{
    public class Wishlist
    {
        private int wishlistID;
        private int productID;
        private int userID;

        public Wishlist(int wishlistID, int productID, int userID)
        {
            this.wishlistID = wishlistID;
            this.productID = productID;
            this.userID = userID;
        }
        
        public Wishlist(int productID, int userID)
        {
            this.productID = productID;
            this.userID = userID;
        }

        public int WishlistID
        { get { return wishlistID; } }

        public int ProductID
        { get { return productID; } }
        public int UserID
        { get { return userID; } }

    }
}
