using System.Data.Common;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Lfde.SentryDemo.Api.Data;

/// <summary>
/// Simulates a remote database (~20 ms per query). Local SQLite answers in ~1 ms,
/// which is below Sentry's N+1 detection threshold.
/// </summary>
public class LatencyInterceptor : DbCommandInterceptor
{
    private static readonly TimeSpan Latency = TimeSpan.FromMilliseconds(20);

    public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(
        DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result,
        CancellationToken cancellationToken = default)
    {
        await Task.Delay(Latency, cancellationToken);
        return result;
    }
}
