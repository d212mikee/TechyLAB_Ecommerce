using DomainLayer.ClassModels;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages.Shared
{
    public class WishlistModel : PageModel
    {
        private readonly IOrderManagement orderManagement;
        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }
        [BindProperty(SupportsGet = true)]
        public int productID { get; set; }
        [BindProperty]
        public List<WishList> ViewWhishlist { get; set; } = new List<WishList>();

        public WishlistModel(IOrderManagement orderManagement)
        {
            this.orderManagement = orderManagement;
        }
        public void OnGet()
        {
        }
    }
}
