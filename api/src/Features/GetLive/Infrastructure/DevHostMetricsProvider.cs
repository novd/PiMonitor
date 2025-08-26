namespace PiMonitor.Api.src.Features.GetLive.Infrastructure;
public sealed class DevHostMetricsProvider : IHostMetricsProvider
{
    private readonly Random _rng = new();

    public Task<LiveSample> GetSnapshotAsync(bool _, CancellationToken ct)
    {
        var cpu = 10 + _rng.NextDouble() * 20;
        var total = 8_000.0;
        var used = 2_500 + _rng.NextDouble() * 500;

        var sample = new LiveSample(
            Timestamp: DateTimeOffset.UtcNow,
            CpuTotal: Math.Round(cpu, 2),
            RamUsedMb: Math.Round(used, 1),
            RamTotalMb: total,
            RamUsedPercent: Math.Round(used / total * 100, 1),
            CpuTempCelsius: 45 + _rng.NextDouble() * 5,
            GpuTempCelsius: 46 + _rng.NextDouble() * 5,
            SocTempCelsius: null);

        return Task.FromResult(sample);
    }
}
