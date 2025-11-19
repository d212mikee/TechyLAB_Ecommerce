using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class DeviceDetailsModel : PageModel
    {
        [BindProperty(Name = "productID")]
        public int productID { get; set; }
        public int userID { get; set; }
        public string productName { get; set; }

        [BindProperty]
        public ProductDetails deviceDetails { get; set; } = default!;
        [BindProperty]
        public ReviewDetails reviewDetails { get; set; }
        [BindProperty]
        public List<ReviewDetails> ProductReviews { get; set; } = new List<ReviewDetails>();

        private readonly IStoreManagement storeManagement;
        private readonly IOrderManagement orderManagement;
        private readonly IReviewManagement reviewManagement;
        public string StockMessage { get; set; } = string.Empty;

        public DeviceDetailsModel(IStoreManagement storeManagement, IOrderManagement orderManagement, IReviewManagement reviewManagement)
        {
            this.storeManagement = storeManagement;
            this.orderManagement = orderManagement;
            this.reviewManagement = reviewManagement;
        }

        public void OnGet(string productName)
        {
            deviceDetails = storeManagement.GetDeviceDetails(productName);
            productID = storeManagement.GetProductID(productName);
            ProductReviews = reviewManagement.GetReviewsByProductID(productID);
        }

        public IActionResult OnPostAddToCart()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/SignIn"); // Redirect to login if not authenticated
            }
                            
            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims


            // Call the AddToCart method to insert the order and order details
            if (!storeManagement.IsStockAvailable(productID))
            {
                StockMessage = "Insufficient stock available for this product.";
                deviceDetails = storeManagement.GetDeviceDetails(productName); 
                return Page(); 
            }
            orderManagement.AddToCart(userID, productID);
            storeManagement.DecreaseStock(productID);
            
            

            return RedirectToPage("/ShoppingCart");
        }

        public IActionResult OnPostAddReview()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/SignIn"); // Redirect to login if not authenticated
            }

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims

            reviewManagement.AddReview(reviewDetails.review, reviewDetails.rating, productID, userID);

            return RedirectToPage("/AllDevices");
        }

        public IActionResult OnPostAddToWishlist()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToPage("/SignIn"); // Redirect to login if not authenticated
            }

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims

            orderManagement.AddWishlist(userID, productID);
           

            return RedirectToPage("/Wishlist");
        }


    }
}
