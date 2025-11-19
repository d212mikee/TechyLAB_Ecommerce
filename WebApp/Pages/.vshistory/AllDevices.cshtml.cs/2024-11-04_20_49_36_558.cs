using DomainLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class AllDevicesModel : PageModel
    {
        private readonly IStoreManagement storeManagement;
        public List<Product> StoreInventory { get; set; } = new List<Product>();

        public AllDevicesModel(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }
        
        public async Task OnGetAsync()  //wait for long tasks TO complete
        {
            var allProducts = await storeManagement.GetAllDevices();
            StoreInventory.AddRange(allProducts);
            
        }
    }
}
