using DomainLayer;
using DomainLayer.ClassModels;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public UserRegister person { get; set; }
        private readonly IUserManagement userManagement;

        public RegisterModel(IUserManagement userManagement)
        {
            this.userManagement = userManagement;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            userManagement.AddUser(person.UserName, person.FirstName, person.LastName, person.Password, person.Email, person.PhoneNumber, person.Role);

            TempData["SuccessMessage"] = $"Thank you for registering, {person.UserName}. Please sign in to continue.";
            return RedirectToPage("/SignIn");
        }
    }
}
