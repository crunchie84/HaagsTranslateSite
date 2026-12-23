using System;
using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace HaagsVertaler
{
  public static class RateLimits
  {
    public const string Api = "api";
    public const string Mcp = "mcp";
    public const string Form = "form";

    private static readonly TimeSpan Window = TimeSpan.FromMinutes(1);

    public static IServiceCollection AddHaagsRateLimits(this IServiceCollection services)
    {
      return services.AddRateLimiter(options =>
      {
        options.AddPolicy(Api, context => PerIp(context, 60));
        options.AddPolicy(Form, context => PerIp(context, 60));

        // Ruimer dan de API: gebruikers van gehoste agents (Claude, ChatGPT) delen
        // de IP-adressen van hun aanbieder.
        options.AddPolicy(Mcp, context => PerIp(context, 300));

        options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        options.OnRejected = async (context, cancellationToken) =>
        {
          var response = context.HttpContext.Response;
          if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
            response.Headers.RetryAfter = Math.Ceiling(retryAfter.TotalSeconds).ToString(CultureInfo.InvariantCulture);

          const string message = "Te veel verzoeken. Probeer het over een minuut opnieuw.";
          if (context.HttpContext.Request.HasFormContentType)
          {
            response.ContentType = "text/plain; charset=utf-8";
            await response.WriteAsync(message, cancellationToken);
          }
          else
          {
            await response.WriteAsJsonAsync(new { error = message }, cancellationToken);
          }
        };
      });
    }

    private static RateLimitPartition<string> PerIp(HttpContext context, int permitLimit)
    {
      return RateLimitPartition.GetFixedWindowLimiter(
        context.Connection.RemoteIpAddress?.ToString() ?? "onbekend",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = permitLimit, Window = Window });
    }
  }
}
