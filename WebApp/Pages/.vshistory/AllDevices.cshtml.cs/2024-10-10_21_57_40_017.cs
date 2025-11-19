using DomainLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class AllDevicesModel : PageModel
    {
        private readonly IstoreManagement storeManagement;
        public List<Product> StoreInventory { get; set; } = new List<Product>();

        public AllDevicesModel(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }
        public void OnGet()
        {
        }

        public async Task OnGetAsync()
        {
          
            var allProducts = await storeManagement.GetAllDevices();
            StoreInventory.AddRange(allProducts);
            
        }
    }
}
