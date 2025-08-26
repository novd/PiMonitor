namespace PiMonitor.Api.src.Features.GetLive.Infrastructure;
public interface IHostMetricsProvider
{
    Task<LiveSample> GetSnapshotAsync(bool includeIdleBreakdown, CancellationToken ct);
}
