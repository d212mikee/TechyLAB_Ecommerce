using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LogicLayer;
using LogicLayer.ManagementInterfaces;

namespace WebApp.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IOrderManagement orderManagement;
        private readonly IStoreManagement storeManagement;

        public IndexModel(ILogger<IndexModel> logger, IOrderManagement orderManagement)
        {
            _logger = logger;
            this.orderManagement = orderManagement;
        }

        public void OnGet()
        {

        }
    }
}
