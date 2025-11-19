using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using DomainLayer;
using LogicLayer.ManagementInterfaces;

namespace WebApp.Pages
{
    public class SignInModel : PageModel
    {
        [BindProperty]
        public UserAuthentication person { get; set; }
        private readonly IUserManagement userManagement;

        public SignInModel(IUserManagement userManagement)
        {
            this.userManagement = userManagement;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync() //indicates this method might take time to complete
        {
            if (!ModelState.IsValid) //check for valid data server side
            {
                return Page();
            }

            // Call the combined method for authentication and get user ID
            int? userID = await userManagement.AuthenticateAndGetUserID(person.UserName, person.Password);

            if (userID.HasValue) // Authentication successful
            {
                var claims = new List<Claim> //claim stores the userdata on the server side
            {
                new Claim(ClaimTypes.Name, person.UserName),
                new Claim("UserID", userID.Value.ToString()),
            };

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var authProperties = new AuthenticationProperties
                {
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

                return RedirectToPage("/Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password, please try again.");
                return Page();
            }
        }
    }
}
