using _24s1_qsd_server.Exceptions.BvhFile;
using Microsoft.AspNetCore.Diagnostics;

namespace _24s1_qsd_server.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        private readonly ILogger<GlobalExceptionHandler> _logger;

        public GlobalExceptionHandler(ILogger<GlobalExceptionHandler> logger)
        {
            _logger = logger;
        }

        public async ValueTask<bool> TryHandleAsync(
            HttpContext context,
            Exception exception,
            CancellationToken cancellationToken)
        {
            var (statusCode, message) = ExceptionMapper.MapException(exception);
            _logger.LogError(exception, message);

            var response = new
            {
                status = statusCode,
                message = message,
                detail = exception.Message
            };

            context.Response.StatusCode = statusCode;
            await context.Response.WriteAsJsonAsync(response, cancellationToken);

            return true;
        }
    }
}
