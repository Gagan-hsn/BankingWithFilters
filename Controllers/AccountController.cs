using Microsoft.AspNetCore.Mvc;

namespace BankingWithFilters.Controllers
{
    public class AccountController : Controller
    {
        public IActionResult Login() => View();

        [HttpPost]
        public IActionResult Login(string username, string password, string role)
        {
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                HttpContext.Session.SetString("IS_LOGGED_IN", "true");
                HttpContext.Session.SetString("USER_ROLE", role);
                return RedirectToAction("Dashboard", "Banking");
            }

            ViewData["Error"] = "Invalid login!";
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
