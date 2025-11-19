using DomainLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class AllAccessoriesModel : PageModel
    {
        private readonly IstoreManagement storeManagement;
        public List<Product> StoreInventory { get; set; } = new List<Product>();

        public AllAccessoriesModel(IstoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public async Task OnGetAsync()
        {
            var allProducts = await storeManagement.GetAllAccessories();
            StoreInventory.AddRange(allProducts);

        }



    }
}
