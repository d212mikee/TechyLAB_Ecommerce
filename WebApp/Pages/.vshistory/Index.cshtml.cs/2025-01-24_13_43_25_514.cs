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
        private readonly IAlgorithmManagement algorithmManagement;
        [BindProperty]
        public List<Product> TopPurchasedProducts { get; set; }
        [BindProperty]
        public List<Product> TopRatedProducts { get; set; }
        [BindProperty]
        public List<Product> SimilarProducts { get; set; }
        [BindProperty]
        public List<Product> WishlistedSimilarProducts { get; set; }
        [BindProperty]
        public List<Product> WishlistedSimilarProductsByCPU { get; set; }
        [BindProperty]
        public List<Product> WishlistedSimilarProductsByGPU { get; set; }


        public IndexModel(ILogger<IndexModel> logger, IOrderManagement orderManagement, IStoreManagement storeManagement, IAlgorithmManagement algorithmManagement)
        {
            _logger = logger;
            this.orderManagement = orderManagement;
            this.storeManagement = storeManagement;
            this.algorithmManagement = algorithmManagement;
        }

        public async Task OnGetAsync(int productID) //productId for top purchased recommendation
        {
            if (User?.Identity?.IsAuthenticated == true)
            {
                var userIDClaim = User.FindFirst("UserID");
                if (userIDClaim == null)
                {
                    throw new Exception("User ID claim not found.");
                }

                var userID = int.Parse(userIDClaim.Value); 

                TopPurchasedProducts =  algorithmManagement.RecommendTopPurchasedProducts(productID);

                //SimilarProducts = algorithmManagement.RecommendProductsByUserHistory(userID);

                WishlistedSimilarProducts = algorithmManagement.RecommendProductsByUserWishlist(userID); //by price

                WishlistedSimilarProductsByCPU = await algorithmManagement.RecommendProductsByUserWishlistByCPU(userID);

                WishlistedSimilarProductsByGPU = await algorithmManagement.RecommendProductsByUserWishlistByGPU(userID);

                var count = SimilarProducts.Count();
            }

        }
    }
}
