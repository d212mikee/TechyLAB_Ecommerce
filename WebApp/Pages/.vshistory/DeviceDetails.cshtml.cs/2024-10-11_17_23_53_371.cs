using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class DeviceDetailsModel : PageModel
    {
       
        public int productID { get; set; }

   
        public int userID { get; set; }

        [BindProperty]
        public ProductDetails deviceDetails { get; set; } = default!;

        private readonly IstoreManagement storeManagement;

        public DeviceDetailsModel(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public void OnGet(int productID)
        {
            deviceDetails = storeManagement.GetDeviceDetails(productID);

            if (deviceDetails != null)
            {
                this.productID = productID;  // Optionally set it to the property, though you may not need it directly.
            }
        }
    }
}
