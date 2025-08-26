using PiMonitor.Api.src.Features.GetLive.Infrastructure;

namespace PiMonitor.Api.src.Features.GetLive;
public sealed class GetLiveUseCase(IHostMetricsProvider metrics)
{
    public async IAsyncEnumerable<LiveSample> Execute(
        GetLiveRequest request,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct)
    {
        var interval = request.Interval is { } i && i >= TimeSpan.FromMilliseconds(200)
            ? i : TimeSpan.FromSeconds(1);

        yield return await metrics.GetSnapshotAsync(request.IncludeIdleBreakdown, ct);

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

            yield return await metrics.GetSnapshotAsync(request.IncludeIdleBreakdown, ct);
        }
    }
}
