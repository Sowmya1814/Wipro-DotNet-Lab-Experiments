using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Experiment04_SessionCookiesFilters.Filters
{
    public class ExecutionTimeFilter : IActionFilter
    {
        private readonly ILogger<ExecutionTimeFilter> _logger;
        private Stopwatch _stopwatch = new Stopwatch();

        public ExecutionTimeFilter(
            ILogger<ExecutionTimeFilter> logger)
        {
            _logger = logger;
        }

        public void OnActionExecuting(
            ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();

            _logger.LogInformation(
                "Action Started: {Action}",
                context.ActionDescriptor.DisplayName);
        }

        public void OnActionExecuted(
            ActionExecutedContext context)
        {
            _stopwatch.Stop();

            _logger.LogInformation(
                "Action Completed: {Action} | Execution Time: {Time} ms",
                context.ActionDescriptor.DisplayName,
                _stopwatch.ElapsedMilliseconds);
        }
    }
}