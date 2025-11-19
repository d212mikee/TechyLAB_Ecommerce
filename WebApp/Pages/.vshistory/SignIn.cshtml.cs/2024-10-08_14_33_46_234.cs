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
        public Person person { get; set; }
        private readonly IuserManagement userManagement;

        public SignInModel(IuserManagement userManagement)
        {
            this.userManagement = userManagement;
        }

        public void OnGet()
        {
        }
    }
}
