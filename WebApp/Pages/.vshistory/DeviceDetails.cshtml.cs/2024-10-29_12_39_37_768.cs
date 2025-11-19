using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class DeviceDetailsModel : PageModel
    {
        [BindProperty(Name = "productID")]
        public int productID { get; set; }
        public int userID { get; set; }

        [BindProperty]
        public ProductDetails deviceDetails { get; set; } = default!;

        private readonly IstoreManagement storeManagement;

        public DeviceDetailsModel(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public IActionResult OnGet(int productID)
        {
            this.productID = productID;
            deviceDetails = storeManagement.GetDeviceDetails(productID);

            if (deviceDetails == null)
            {
                return RedirectToPage("/Error");
            }
            return Page();
        }


    }
}
