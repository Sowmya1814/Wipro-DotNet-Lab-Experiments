using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Experiment04_SessionCookiesFilters.Filters
{
    public class CustomExceptionFilter : IExceptionFilter
    {
        private readonly ILogger<CustomExceptionFilter> _logger;

        public CustomExceptionFilter(
            ILogger<CustomExceptionFilter> logger)
        {
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            _logger.LogError(
                context.Exception,
                "An unexpected error occurred.");

            context.Result = new ViewResult
            {
                ViewName = "FriendlyError",
                StatusCode = 500
            };

            context.ExceptionHandled = true;
        }
    }
}