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
        public List<Product> TopPurchasedProducts { get; set; }
        [BindProperty]
        public List<Product> TopRatedProducts { get; set; }
        [BindProperty]
        public List<Product> SimilarProducts { get; set; }


        public IndexModel(ILogger<IndexModel> logger, IOrderManagement orderManagement, IStoreManagement storeManagement)
        {
            _logger = logger;
            this.orderManagement = orderManagement;
            this.storeManagement = storeManagement;
        }

        public void OnGet(int productID)
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var userIDClaim = User.FindFirst("UserID");
                if (userIDClaim == null)
                {
                    throw new Exception("User ID claim not found.");
                }

                var userID = int.Parse(userIDClaim.Value); 
                TopPurchasedProducts =  storeManagement.RecommendTopPurchasedProducts(productID);


                foreach (var item in TopPurchasedProducts)
                {
                    if (item is Device)
                    {
                        item.productTypeName = "device";
                    }
                    else if (item is Product)
                    {
                        item.productTypeName = "device";

                    }

                }
                
            }

        }
    }
}
