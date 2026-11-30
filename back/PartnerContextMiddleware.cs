namespace Lfde.SentryDemo.Api;

/// <summary>
/// Reads the demo partner sent by the Angular app and attaches it to the Sentry scope,
/// so every backend issue shows who was affected and which partner segment.
/// </summary>
public class PartnerContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context, IHub hub)
    {
        var partnerId = context.Request.Headers["X-Partner-Id"].ToString();
        var segment = context.Request.Headers["X-Partner-Segment"].ToString();

        if (!string.IsNullOrEmpty(partnerId))
        {
            hub.ConfigureScope(scope =>
            {
                scope.User = new SentryUser { Id = partnerId, Username = partnerId };
                scope.SetTag("partner.segment", string.IsNullOrEmpty(segment) ? "unknown" : segment);
            });
        }

        await next(context);
    }
}
