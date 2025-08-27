using PiMonitor.Api.src.Common.Infrastructure.HostMetrics;

namespace PiMonitor.Api.src.Features.GetStaticMetrics;

public sealed class GetStaticMetricsUseCase(IHostMetricsProvider metrics)
{
    public async Task<StaticMetricsResponse> Execute(CancellationToken ct)
    {
        var staticMetrics = await metrics.GetStaticMetricsAsync(ct);
        
        return MapToResponse(staticMetrics);
    }

    private static StaticMetricsResponse MapToResponse(StaticMetrics metrics) => new(
        Uptime: metrics.Uptime,
        DiskUsedGb: metrics.DiskUsedGb,
        DiskTotalGb: metrics.DiskTotalGb);
}