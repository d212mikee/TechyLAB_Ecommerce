using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using DomainLayer;

namespace WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IOrderManagement orderManagement;
        private readonly IStoreManagement storeManagement;
        [BindProperty]
        public List<Product> RecommendedProducts { get; set; }


        public IndexModel(ILogger<IndexModel> logger, IOrderManagement orderManagement)
        {
            _logger = logger;
            this.orderManagement = orderManagement;
        }

        public void OnGet()
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var userIDClaim = User.FindFirst("UserID");
                if (userIDClaim == null)
                {
                    throw new Exception("User ID claim not found.");
                }

                var userID = int.Parse(userIDClaim.Value); 
                RecommendedProducts =  orderManagement.RecommendProductsByUserHistory(userID);
            }

        }
    }
}
