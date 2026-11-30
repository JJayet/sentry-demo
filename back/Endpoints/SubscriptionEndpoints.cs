using Lfde.SentryDemo.Api.Data;

namespace Lfde.SentryDemo.Api.Endpoints;

public static class SubscriptionEndpoints
{
    public record SubscribeRequest(int FundId, decimal Amount);

    public static void MapSubscriptionEndpoints(this RouteGroupBuilder api)
    {
        api.MapPost("/subscriptions", async (SubscribeRequest req, HttpContext http, AppDb db, ILogger<SubscribeRequest> logger) =>
        {
            var partnerId = http.Request.Headers["X-Partner-Id"].ToString();
            var fund = await db.Funds.FindAsync(req.FundId);
            if (fund is null) return Results.NotFound();

            logger.LogInformation("Subscription requested: {Amount} EUR on {Isin} by {Partner}", req.Amount, fund.Isin, partnerId);

            var shares = SharesCalculator.Compute(req.Amount, fund.Nav);

            db.Subscriptions.Add(new Subscription
            {
                PartnerId = partnerId,
                FundId = fund.Id,
                Amount = req.Amount,
                Shares = shares,
                CreatedAt = DateTimeOffset.UtcNow,
            });
            await db.SaveChangesAsync();

            return Results.Ok(new { fund.Isin, req.Amount, Shares = shares });
        });
    }
}

public static class SharesCalculator
{
    // BUG (on purpose): a suspended fund has NAV = 0 → DivideByZeroException → HTTP 500.
    // Fix for the "release 1.0.1" part of the demo:
    //   if (nav <= 0) throw new FundSuspendedException(...)  and return a 409 instead.
    public static decimal Compute(decimal amount, decimal nav) => Math.Round(amount / nav, 4);
}
