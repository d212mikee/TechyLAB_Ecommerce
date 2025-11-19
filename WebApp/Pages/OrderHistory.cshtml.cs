using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DomainLayer.ClassModels;
using LogicLayer.ManagementInterfaces;
using LogicLayer;

namespace WebApp.Pages
{
    public class OrderHistoryModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int orderID { get; set; }
        [BindProperty]
        public OrderList orderList { get; set; }
        [BindProperty]
        public List<OrderList> ViewProcessedOrders { get; set; } = new List<OrderList>();
        [BindProperty]
        public List<OrderList> ViewDeliveryOrders { get; set; } = new List<OrderList>();
        [BindProperty]
        public List<OrderList> ViewFinishedOrders { get; set; } = new List<OrderList>();
        private readonly IStoreManagement storeManagement;
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;

        public OrderHistoryModel(IUserManagement userManagement, IOrderManagement orderManagement, IStoreManagement storeManagement)
        {
            this.userManagement = userManagement;
            this.orderManagement = orderManagement;
            this.storeManagement = storeManagement;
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

            ViewProcessedOrders = orderManagement.GetProcessedOrdersByUserID(userID);
            ViewDeliveryOrders = orderManagement.GetDeliveryOrdersByUserID(userID);
            ViewFinishedOrders = orderManagement.GetFinishedOrdersByUserID(userID);
            return Page();
        }
    }
}
