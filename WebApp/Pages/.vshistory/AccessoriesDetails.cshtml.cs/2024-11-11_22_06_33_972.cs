using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using DomainLayer.ClassModels;
using LogicLayer;

namespace WebApp.Pages
{
    public class AccessoriesDetailsModel : PageModel
    {

        [BindProperty(Name = "productID")]
        public int productID { get; set; }
        public int userID { get; set; }
        public string productName { get; set; }

        [BindProperty]
        public ProductDetails accessoriesDetails { get; set; } = default!;

        private readonly IStoreManagement storeManagement;

        public AccessoriesDetailsModel(IStoreManagement storeManagement)
        {
            this.storeManagement = storeManagement;
        }

        public void OnGet(string productName)
        {
            //this.productID = productID;
            accessoriesDetails = storeManagement.GetAccessoriesDetails(productName);
        }
       
    }
}
