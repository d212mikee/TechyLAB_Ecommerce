using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer;
using LogicLayer.ManagementInterfaces;
using DomainLayer.ClassModels;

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

        public ShoppingCartModel(IOrderManagement orderManagement)
        {
            this.orderManagement = orderManagement;
        }

        public void OnGet()
        {
        }
    }
}
