using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class ShippingInfoModel : PageModel
    {
        [BindProperty]
        public ShippingDetails shipping {  get; set; }
        [BindProperty]
        public OrderList order { get; set; }

        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;

        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int orderID { get; set; }
        [BindProperty]
        public List<OrderList> ViewOrder { get; set; } = new List<OrderList>();
        [BindProperty(SupportsGet = true)]
        public decimal totalPrice { get; set; }
        public decimal discountedTotalPrice { get; set; }


        public ShippingInfoModel(IOrderManagement orderManagement, IUserManagement userManagement)
        {
            this.orderManagement = orderManagement;
            this.userManagement = userManagement;
        }


        public IActionResult OnGet()
        {
            
            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims


            ViewOrder = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);
            //orderID = orderManagement.GetOrderID(userID);
            if(userManagement.UserHaveAddress(userID)) 
            {
                shipping = userManagement.GetShippingDetails(userID);
            }

            discountedTotalPrice = TempData["discountedTotalPrice"] != null ? (decimal)TempData["discountedTotalPrice"] : 0;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            //if (!ModelState.IsValid)
            //{
            //    return Page();
            //}

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value);

            if (userManagement.UserHaveAddress(userID))
            {

                userManagement.UpdateAddress(shipping.address, shipping.city, shipping.zipcode, shipping.country, shipping.phoneNumber);
            }
            else 
            {
                userManagement.AddAddress(userID, shipping.address, shipping.city, shipping.zipcode, shipping.country, shipping.phoneNumber);
            }

            orderID = orderManagement.GetActiveOrderID(userID);
            if (orderID != 0) // Ensure orderID is valid before attempting checkout
            {
                orderManagement.OrderCheckout(orderID, order.OrderDate, discountedTotalPrice);
            }


            return RedirectToPage("/Index");
        }
    }
}
