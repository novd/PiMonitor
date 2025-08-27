namespace PiMonitor.Api.src.Common.Infrastructure.HostMetrics;
public sealed class DevHostMetricsProvider : IHostMetricsProvider
{
    private readonly Random _rng = new();

    public Task<LiveMetrics> GetLiveMetricsAsync(bool _, CancellationToken ct)
    {
        var cpu = 10 + _rng.NextDouble() * 20;
        var total = 8_000.0;
        var used = 2_500 + _rng.NextDouble() * 500;

        var sample = new LiveMetrics(
            Timestamp: DateTimeOffset.UtcNow,
            CpuTotal: Math.Round(cpu, 2),
            RamUsedMb: Math.Round(used, 1),
            RamTotalMb: total,
            RamUsedPercent: Math.Round(used / total * 100, 1),
            CpuTempCelsius: 45 + _rng.NextDouble() * 5);

        return Task.FromResult(sample);
    }

    public Task<StaticMetrics> GetStaticMetricsAsync(CancellationToken ct)
    {
        var uptime = TimeSpan.FromHours(48 + _rng.NextDouble() * 24);
        var diskTotal = 100 + _rng.NextDouble() * 50;
        var diskUsed = diskTotal * (0.3 + _rng.NextDouble() * 0.4);

        var metrics = new StaticMetrics(
            Uptime: uptime,
            DiskUsedGb: Math.Round(diskUsed, 1),
            DiskTotalGb: Math.Round(diskTotal, 1));

        return Task.FromResult(metrics);
    }
}
