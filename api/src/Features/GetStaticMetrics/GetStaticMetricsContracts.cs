namespace PiMonitor.Api.src.Features.GetStaticMetrics;

public sealed record StaticMetricsResponse(
    TimeSpan Uptime,
    double DiskUsedGb,
    double DiskTotalGb);