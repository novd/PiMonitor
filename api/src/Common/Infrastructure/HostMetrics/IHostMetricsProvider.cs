namespace PiMonitor.Api.src.Common.Infrastructure.HostMetrics;

public interface IHostMetricsProvider
{
    Task<LiveMetrics> GetLiveMetricsAsync(bool includeIdleBreakdown, CancellationToken ct);
    Task<StaticMetrics> GetStaticMetricsAsync(CancellationToken ct);
}
