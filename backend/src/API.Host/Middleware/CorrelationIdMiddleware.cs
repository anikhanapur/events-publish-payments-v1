using System.Text.RegularExpressions;

namespace ExhibitionPlatform.API.Host.Middleware;

public class CorrelationIdMiddleware(RequestDelegate next)
{
    private const string HeaderName = "X-Correlation-Id";
    // Only accept safe chars; reject anything that could inject CRLF into logs or headers
    private static readonly Regex SafeId = new(@"^[A-Za-z0-9._\-]{1,64}$", RegexOptions.Compiled);

    public async Task InvokeAsync(HttpContext context)
    {
        var incoming = context.Request.Headers[HeaderName].FirstOrDefault();
        var correlationId = incoming is not null && SafeId.IsMatch(incoming)
            ? incoming
            : Guid.NewGuid().ToString();

        context.Response.Headers[HeaderName] = correlationId;
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", correlationId))
        {
            await next(context);
        }
    }
}
