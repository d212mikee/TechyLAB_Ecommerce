using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DomainLayer.ClassModels;

namespace WebApp.Pages
{
    public class WishlistModel : PageModel
    {
        private readonly IOrderManagement orderManagement;
        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int productID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int wishlistID { get; set; }
        public int orderID { get; set; }
        [BindProperty]
        public WishList wishList { get; set; }
        [BindProperty]
        public List<WishList> ViewWishlist { get; set; } = new List<WishList>();

        public WishlistModel(IOrderManagement orderManagement)
        {
            this.orderManagement = orderManagement;
        }

        public IActionResult OnGet()
        {
            if (!User.Identity.IsAuthenticated)
            {

                ViewData["Message"] = "Please Sign In to start shopping";
                return RedirectToPage("/SignIn"); // Redirect to login if not authenticated

            }

            var userIDClaim = User.FindFirst("UserID");

            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims

            ViewWishlist = orderManagement.GetWishListByUserID(userID, User.Identity.IsAuthenticated);


            return Page();
        }

        public IActionResult OnPost()
        {

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value);

            orderManagement.RemoveWishlist(wishlistID, userID);

            ViewWishlist = orderManagement.GetWishListByUserID(userID, User.Identity.IsAuthenticated);

            return RedirectToPage("/Index");
        }
    }
}

