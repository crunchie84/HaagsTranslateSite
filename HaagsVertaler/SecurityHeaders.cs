using System.Security.Cryptography;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;

namespace HaagsVertaler
{
  public static class SecurityHeaders
  {
    private const string NonceKey = "csp-nonce";

    /// <summary>Nonce die elke inline script- en style-tag nodig heeft om door de CSP te komen.</summary>
    public static string CspNonce(this HttpContext context) => (string)context.Items[NonceKey]!;

    // X-Frame-Options en X-Content-Type-Options staan in Web.config.
    public static IApplicationBuilder UseSecurityHeaders(this IApplicationBuilder app)
    {
      return app.Use((context, next) =>
      {
        var nonce = RandomNumberGenerator.GetHexString(32, lowercase: true);
        context.Items[NonceKey] = nonce;

        var headers = context.Response.Headers;
        headers.ContentSecurityPolicy = string.Join("; ",
          "default-src 'self'",
          $"script-src 'nonce-{nonce}' https://www.googletagmanager.com",
          $"style-src 'self' 'nonce-{nonce}' https://fonts.googleapis.com",
          "font-src https://fonts.gstatic.com",
          "img-src 'self' https://*.google-analytics.com https://*.googletagmanager.com",
          "connect-src 'self' https://*.google-analytics.com https://*.analytics.google.com https://*.googletagmanager.com",
          "object-src 'none'",
          "base-uri 'none'",
          "form-action 'self'",
          "frame-ancestors 'none'");
        headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
        headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=(), payment=(), usb=()";

        return next(context);
      });
    }
  }
}
