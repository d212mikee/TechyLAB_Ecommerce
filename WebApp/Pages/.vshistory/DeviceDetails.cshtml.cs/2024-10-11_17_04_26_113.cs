using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class DeviceDetailsModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public int productID { get; set; }

        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }

        [BindProperty]
        public ProductDetails deviceDetails { get; set; }

        private readonly IstoreManagement storeManagement;

        public DeviceDetailsModel(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public void OnGet(int productID)
        {
            deviceDetails = storeManagement.GetDeviceDetails(productID);
        }
    }
}
