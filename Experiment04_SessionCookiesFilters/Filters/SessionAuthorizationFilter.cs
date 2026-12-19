using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Experiment04_SessionCookiesFilters.Filters
{
    public class SessionAuthorizationFilter : Attribute,
        IAuthorizationFilter
    {
        public void OnAuthorization(
            AuthorizationFilterContext context)
        {
            var username = context.HttpContext.Session
                .GetString("LoggedInUser");

            if (string.IsNullOrEmpty(username))
            {
                context.Result = new RedirectToActionResult(
                    "Login",
                    "Account",
                    null);
            }
        }
    }
}