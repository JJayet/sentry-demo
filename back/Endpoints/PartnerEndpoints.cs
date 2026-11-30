using Lfde.SentryDemo.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace Lfde.SentryDemo.Api.Endpoints;

public static class PartnerEndpoints
{
    public record LineDto(string Fund, decimal Shares, decimal Value);
    public record PortfolioDto(string PartnerId, string Name, decimal Total, List<LineDto> Lines);

    public static void MapPartnerEndpoints(this RouteGroupBuilder api)
    {
        api.MapGet("/partners/{id}/portfolio", async (string id, AppDb db, ILogger<PortfolioDto> logger) =>
        {
            var partner = await db.Partners
                .Include(p => p.Holdings).ThenInclude(h => h.Fund)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
            if (partner is null) return Results.NotFound();

            var lines = new List<LineDto>();
            foreach (var h in partner.Holdings)
            {
                try
                {
                    // BUG (on purpose): orphan holding without fund → NullReferenceException.
                    lines.Add(new LineDto(h.Fund!.Name, h.Shares, h.Shares * h.Fund.Nav));
                }
                catch (NullReferenceException ex)
                {
                    // Handled error: the page still loads, but Sentry gets the exception + a log.
                    SentrySdk.CaptureException(ex, scope => scope.SetExtra("holdingId", h.Id));
                    // Warning (not Error): LogError would open a second, duplicate Sentry issue.
                    logger.LogWarning("Holding {HoldingId} skipped: missing fund", h.Id);
                }
            }

            return Results.Ok(new PortfolioDto(partner.Id, partner.Name, lines.Sum(l => l.Value), lines));
        });
    }
}
