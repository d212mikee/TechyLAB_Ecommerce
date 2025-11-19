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
        public string productName { get; set; }

        [BindProperty]
        public ProductDetails deviceDetails { get; set; } = default!;

        private readonly IStoreManagement storeManagement;

        public DeviceDetailsModel(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public void OnGet(string productName)
        {
            //this.productID = productID;
            deviceDetails = storeManagement.GetDeviceDetails(productName);
        }



    }
}
