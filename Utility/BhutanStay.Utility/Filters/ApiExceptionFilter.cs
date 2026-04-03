using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace BhutanStay.Utility.Filters;

public class ApiExceptionFilter(ILoggerFactory loggerFactory) : ExceptionFilterAttribute
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<ApiExceptionFilter>();

    private enum Origin
    {
        Action,
        ValidationError,
        Unhandled
    }
}