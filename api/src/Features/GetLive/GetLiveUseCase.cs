using PiMonitor.Api.src.Common.Infrastructure.HostMetrics;

namespace PiMonitor.Api.src.Features.GetLive;
public sealed class GetLiveUseCase(IHostMetricsProvider metrics)
{
    public async IAsyncEnumerable<LiveSample> Execute(
        GetLiveRequest request,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var interval = request.Interval is { } i && i >= TimeSpan.FromMilliseconds(200)
            ? i : TimeSpan.FromSeconds(1);

        yield return MapToLiveSample(await metrics.GetLiveMetricsAsync(request.IncludeIdleBreakdown, ct));

        while (ct.IsCancellationRequested == false)
        {
            try
            {
                await Task.Delay(interval, ct);
            }
            catch (TaskCanceledException)
            {
                yield break;
            }

            yield return MapToLiveSample(await metrics.GetLiveMetricsAsync(request.IncludeIdleBreakdown, ct));
        }
    }

    private static LiveSample MapToLiveSample(LiveMetrics metrics) => new(
        Timestamp: metrics.Timestamp,
        CpuTotal: metrics.CpuTotal,
        RamUsedMb: metrics.RamUsedMb,
        RamTotalMb: metrics.RamTotalMb,
        RamUsedPercent: metrics.RamUsedPercent,
        CpuTempCelsius: metrics.CpuTempCelsius);
}
