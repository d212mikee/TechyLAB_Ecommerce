using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using DomainLayer.ClassModels;
using DomainLayer;
using DomainLayer.Discounts;

namespace WebApp.Pages
{
    public class ShoppingCartModel : PageModel
    {
        private readonly IOrderManagement orderManagement;
        private readonly IStoreManagement storeManagement;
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


        public ShoppingCartModel(IOrderManagement orderManagement, IStoreManagement storeManagement)
        {
            this.orderManagement = orderManagement;
            this.storeManagement = storeManagement;
        }

        public async Task<IActionResult> OnGet()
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

            if (orderID == 0)
            {
                // Fetch the orderID if not explicitly passed
                var orders = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);
                if (orders != null && orders.Count > 0)
                {
                    orderID = orders.First().orderID; // Set the orderID from the first order (or handle appropriately)
                }
                
            }


            ViewOrder = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);

            totalPrice = ViewOrder.Sum(order => order.price);
            await ApplyAutomaticDiscountIfEligible(orderID, totalPrice);



            return Page(); 

        }

        public async Task<IActionResult> OnPost(int orderID, int productID)
        {

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value);

            orderManagement.RemoveFromCart(orderID, productID);
            storeManagement.ReturnStock(productID);

            ViewOrder = orderManagement.GetOrderByUserID(userID, User.Identity.IsAuthenticated);
            totalPrice = ViewOrder.Sum(order => order.price);
            await ApplyAutomaticDiscountIfEligible(orderID, totalPrice);


            return RedirectToPage("/Index");
        }

        public async Task ApplyAutomaticDiscountIfEligible(int orderID, decimal totalPrice)
        {
            if (totalPrice >= 2000m)
            {
                
                var discountType = new AutoDeal();

                var discountedProducts = await orderManagement.ApplyAutomaticDiscountOnWeb(orderID, discountType, totalPrice);

                foreach (var product in discountedProducts)
                {
                    var matchingOrder = ViewOrder.FirstOrDefault(o => o.productID == product.ProductID); //update price in vieworders list
                    if (matchingOrder != null)
                    {
                        matchingOrder.price = product.Price; // Update price in the cart
                    }
                }
                discountedTotalPrice = ViewOrder.Sum(order => order.price);
            }
            else
            {
                discountedTotalPrice = totalPrice;
            }

            
        }
    }
        
}
