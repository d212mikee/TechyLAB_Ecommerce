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
        public List<OrderList> ViewAllOrders { get; set; } = new List<OrderList>();
        private readonly IStoreManagement storeManagement;
        private readonly IOrderManagement orderManagement;
        private readonly IUserManagement userManagement;

        public OrderHistoryModel(IUserManagement userManagement, IOrderManagement orderManagement, IStoreManagement storeManagement)
        {
            this.userManagement = userManagement;
            this.orderManagement = orderManagement;
            this.storeManagement = storeManagement;
        }

        public void OnGet()
        {
        }
    }
}
