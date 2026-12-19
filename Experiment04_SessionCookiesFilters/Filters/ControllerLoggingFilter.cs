using Microsoft.AspNetCore.Mvc.Filters;

namespace Experiment04_SessionCookiesFilters.Filters
{
    public class ControllerLoggingFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(
            ActionExecutingContext context)
        {
            Console.WriteLine(
                "[Controller Filter] Cart action started.");
        }

        public override void OnActionExecuted(
            ActionExecutedContext context)
        {
            Console.WriteLine(
                "[Controller Filter] Cart action completed.");
        }
    }
}