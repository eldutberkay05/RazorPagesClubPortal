using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace RazorClubPortal.Pages.Account
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public string Username { get; set; } = "admin";

        [BindProperty]
        public string Password { get; set; } = "123";

        public string ErrorMessage { get; set; } = string.Empty;

        public void OnGet()
        {
            HttpContext.Session.Clear();
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Lütfen tüm alanları doldurunuz.";
                return Page();
            }

            if ((Username.ToLower() == "admin" && Password == "123") || 
                (Username.ToLower() == "user" && Password == "123"))
            {
                HttpContext.Session.SetString("UserRole", Username.ToLower() == "admin" ? "Admin" : "User");
                HttpContext.Session.SetString("UserFullName", Username.ToLower() == "admin" ? "Yönetici Admin" : "Ziyaretçi Üye");
                return RedirectToPage("/Index");
            }

            ErrorMessage = "Kullanıcı adı veya şifre hatalı!";
            return Page();
        }
    }
}
