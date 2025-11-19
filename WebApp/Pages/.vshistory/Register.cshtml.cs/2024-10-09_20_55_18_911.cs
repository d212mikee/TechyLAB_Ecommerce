using DomainLayer;
using LogicLayer.ManagementInterfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebApp.Pages
{
    public class RegisterModel : PageModel
    {
        [BindProperty]
        public Person person { get; set; }
        private IuserManagement userManagement;

        public RegisterModel(IuserManagement userManagement)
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

            person.Role = PersonEnum.User;
            userManagement.AddUser(person.UserName, person.FirstName, person.LastName, person.Password, person.Email, person.PhoneNumber, person.Role);

            return RedirectToPage("/SignIn");
        }
    }
}
