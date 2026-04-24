using System;

namespace Practice.WebApi.ActionFilter;

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

public class LogAction : IActionFilter
{
    private readonly ILogger<LogAction> _logger;

    public LogAction(ILogger<LogAction> logger)
    {
        _logger = logger;
    }

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _logger.LogInformation("Action executing: {ActionName}", context.ActionDescriptor.DisplayName);
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _logger.LogInformation("Action executed: {ActionName}", context.ActionDescriptor.DisplayName);
    }
}
