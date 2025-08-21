using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace BankingWithFilters.Filters
{
    public class RoleFilter : IAuthorizationFilter
    {
        private readonly string _role;
        public RoleFilter(string role) => _role = role;

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var userRole = context.HttpContext.Session.GetString("USER_ROLE");
            if (userRole != _role)
            {
                context.Result = new ContentResult
                {
                    Content = "Access Denied! Requires role: " + _role
                };
            }
        }
    }
}
