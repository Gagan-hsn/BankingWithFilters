using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace BankingWithFilters.Filters
{
    public class LoggingFilter : IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            Debug.WriteLine($"[LOG] {DateTime.Now} - Executing {context.ActionDescriptor.DisplayName}");
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            Debug.WriteLine($"[LOG] {DateTime.Now} - Executed {context.ActionDescriptor.DisplayName}");
        }
    }
}
