using Lfde.SentryDemo.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Lfde.SentryDemo.Api.Endpoints;

public static class FundEndpoints
{
    public record FundDto(int Id, string Name, string Isin, string AssetClass, int Sri, decimal Nav, decimal Perf30d);

    public static void MapFundEndpoints(this RouteGroupBuilder api)
    {
        // Fast path: one query with the history joined.
        api.MapGet("/funds", async (AppDb db) =>
        {
            var funds = await db.Funds.Include(f => f.History).AsNoTracking().ToListAsync();
            return funds.Select(f => ToDto(f, f.History));
        });

        // Slow path for the performance demo: N+1 queries + a slow "pricing provider" call.
        api.MapGet("/funds/slow", async (AppDb db, ILogger<FundDto> logger) =>
        {
            var funds = await db.Funds.AsNoTracking().ToListAsync();
            var result = new List<FundDto>();
            foreach (var fund in funds)
            {
                // One query per fund: Sentry flags this as an "N+1 Query" performance issue.
                var history = await db.NavPoints.Where(p => p.FundId == fund.Id).AsNoTracking().ToListAsync();
                result.Add(ToDto(fund, history));
            }

            await CallPricingProviderAsync();
            logger.LogWarning("Fund catalog served from slow path ({Count} funds)", result.Count);
            return result;
        });
    }

    private static async Task CallPricingProviderAsync()
    {
        var span = SentrySdk.GetSpan()?.StartChild("http.client", "GET pricing-provider/quotes");
        await Task.Delay(Random.Shared.Next(1200, 1800));
        span?.Finish();
    }

    private static FundDto ToDto(Fund f, List<NavPoint> history)
    {
        var oldest = history.OrderBy(p => p.Date).FirstOrDefault()?.Value ?? f.Nav;
        var perf = oldest == 0 ? 0 : Math.Round((f.Nav - oldest) / oldest * 100, 2);
        return new FundDto(f.Id, f.Name, f.Isin, f.AssetClass, f.Sri, f.Nav, perf);
    }
}
