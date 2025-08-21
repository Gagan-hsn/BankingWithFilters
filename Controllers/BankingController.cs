using Microsoft.AspNetCore.Mvc;
using BankingWithFilters.Filters;

namespace BankingWithFilters.Controllers
{
    [ServiceFilter(typeof(AuthFilter))] // all actions require login
    public class BankingController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }

        public IActionResult Transfer()
        {
            return View();
        }

        // FIXED: Use TypeFilter for role argument
        [TypeFilter(typeof(RoleFilter), Arguments = new object[] { "Admin" })]
        public IActionResult AdminPanel()
        {
            return View();
        }
    }
}
