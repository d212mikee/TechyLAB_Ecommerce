using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using DomainLayer.ClassModels;
using DomainLayer;

namespace WebApp.Pages
{
    public class ShoppingCartModel : PageModel
    {
        private readonly IOrderManagement orderManagement;
        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int orderID { get; set; }
        [BindProperty]
        public OrderList orderList { get; set; }
        [BindProperty]
        public List<OrderList> ViewOrder { get; set; } = new List<OrderList>();
        public decimal totalPrice { get; set; }
        public decimal discountedTotalPrice { get; set; } 

        private const decimal DiscountThreshold = 2000m;
        private const decimal DiscountPercentage = 0.30m;


        public ShoppingCartModel(IOrderManagement orderManagement)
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


            ViewOrder = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);
            
            totalPrice = ViewOrder.Sum(order => order.price);
            ApplyDiscount();
            TempData["discountedTotalPrice"] = discountedTotalPrice;

            return Page();
        }

        public IActionResult OnPost(int orderID, int productID)
        {

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value);

            orderManagement.RemoveFromCart(orderID, productID);

            ViewOrder = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);
            totalPrice = ViewOrder.Sum(order => order.price);
        
            ApplyDiscount();

            return RedirectToPage("/Index");
        }

        private void ApplyDiscount()
        {
            if (totalPrice > DiscountThreshold)
            {
                discountedTotalPrice = totalPrice - (totalPrice * DiscountPercentage); // Apply 30% discount
            }
            else
            {
                discountedTotalPrice = totalPrice; 
            }
        }
    }
}
