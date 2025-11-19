using DomainLayer;
using LogicLayer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class AllAccessoriesModel : PageModel
    {
        private readonly IStoreManagement storeManagement;
        public List<Product> StoreInventory { get; set; } = new List<Product>();
        public int currentPage { get; set; } = 1;
        public int totalPages { get; set; }
        public int itemsPerPage { get; set; } = 8;

        [BindProperty(SupportsGet = true)]
        public string SearchQuery { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? MinPrice { get; set; }
        [BindProperty(SupportsGet = true)]
        public decimal? MaxPrice { get; set; }
        [BindProperty(SupportsGet = true)]
        public string SortOrder { get; set; }

        public AllAccessoriesModel(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public async Task OnGetAsync(int CurrentPage = 1)  // Wait for long tasks to complete
        {
            this.currentPage = CurrentPage;

            // Fetch filtered results
            var (filteredProducts, totalProducts) = await storeManagement.GetAllFilteredAccessories(
                SearchQuery, MinPrice, MaxPrice, SortOrder, itemsPerPage, CurrentPage
            );

            // Calculate total pages based on the filtered results
            totalPages = (int)System.Math.Ceiling(totalProducts / (double)itemsPerPage);

            // Assign the filtered products to the store inventory
            StoreInventory = filteredProducts;
        }



    }
}
