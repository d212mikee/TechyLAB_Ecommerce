using DomainLayer;
using DomainLayer.ClassModels;
using DomainLayer.Objects;
using LogicLayer.Management;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class MyAccountModel : PageModel
    {
        [BindProperty]
        public UserRegister personalDetails { get; set; }
        private readonly IUserManagement userManagement;
        [BindProperty(SupportsGet = true)]
        public int userID { get; set; }

        public MyAccountModel(IUserManagement userManagement)
        {
            this.userManagement = userManagement;
        }

        public IActionResult OnGet()
        {

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value); // Get the user ID from claims

            //orderID = orderManagement.GetOrderID(userID);
            personalDetails = userManagement.GetUserDetails(userID);



            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
           

            var userIDClaim = User.FindFirst("UserID");
            if (userIDClaim == null)
            {
                throw new Exception("User ID claim not found.");
            }

            var userID = int.Parse(userIDClaim.Value);
            //userManagement.UpdatePersonalDetails(personalDetails.UserName, personalDetails.FirstName, personalDetails.LastName, personalDetails.Password, personalDetails.Email, personalDetails.PhoneNumber);


            return RedirectToPage("/Index");
        }
    }
}
