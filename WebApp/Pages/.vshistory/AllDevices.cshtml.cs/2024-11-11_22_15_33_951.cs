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
        public int currentPage { get; set; } = 1;
        public int totalPages { get; set; }
        public int itemsPerPage { get; set; } = 8;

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
