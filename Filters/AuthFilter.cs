using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BankingWithFilters.Filters
{
    public class AuthFilter : IAuthorizationFilter
    {
        public void OnAuthorization(AuthorizationFilterContext context)
        {
            bool isLoggedIn = context.HttpContext.Session.GetString("IS_LOGGED_IN") == "true";

            if (!isLoggedIn)
            {
                context.Result = new RedirectToActionResult("Login", "Account", null);
            }
        }
    }
}
