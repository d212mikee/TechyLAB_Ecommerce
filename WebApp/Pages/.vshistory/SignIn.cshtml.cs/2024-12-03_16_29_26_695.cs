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

            bool isAuthenticated = await userManagement.AuthenticateUser(person.UserName, person.Password);
            
            if (isAuthenticated)
            {
                int userID = userManagement.GetUserID(person.UserName);

                var claims = new List<Claim> //claim stores the userdata on the server side, cookie on the client side, session stores identity of user and temporary on server side.
                {
                    new Claim(ClaimTypes.Name, person.UserName),
                    new Claim("UserID", userID.ToString()),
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
