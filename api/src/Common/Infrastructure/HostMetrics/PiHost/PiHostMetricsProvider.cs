namespace PiMonitor.Api.src.Common.Infrastructure.HostMetrics.PiHost;

public sealed class PiHostMetricsProvider : IHostMetricsProvider
{
    private CpuTimes? _lastCpu;
    private readonly ProcFsReader _proc = new();

    public async Task<LiveMetrics> GetLiveMetricsAsync(bool _, CancellationToken ct)
    {
        var nowCpu = await ProcFsReader.ReadCpuAsync(ct);
        double cpuPercent = 0;
        if (_lastCpu is not null)
        {
            var totalDelta = nowCpu.Total - _lastCpu.Total;
            var idleDelta = nowCpu.Idle - _lastCpu.Idle;
            cpuPercent = totalDelta > 0 ? (1.0 - idleDelta / totalDelta) * 100.0 : 0.0;
        }
        _lastCpu = nowCpu;

        var mem = await _proc.ReadMemAsync(ct);
        var usedMb = (mem.MemTotalKb - mem.MemAvailableKb) / 1024.0;
        var totalMb = mem.MemTotalKb / 1024.0;
        var usedPct = usedMb / totalMb * 100.0;

        var cpuTemp = await _proc.TryReadTempCAsync("/sys/class/thermal/thermal_zone0/temp", ct);

        return new LiveMetrics(
            Timestamp: DateTimeOffset.UtcNow,
            CpuTotal: Math.Clamp(Math.Round(cpuPercent, 2), 0, 100),
            RamUsedMb: Math.Round(usedMb, 1),
            RamTotalMb: Math.Round(totalMb, 1),
            RamUsedPercent: Math.Round(usedPct, 1),
            CpuTempCelsius: cpuTemp);
    }

    public async Task<StaticMetrics> GetStaticMetricsAsync(CancellationToken ct)
    {
        var uptime = await GetUptimeAsync(ct);
        var (usedGb, totalGb) = await GetDiskSpaceAsync(ct);

        return new StaticMetrics(
            Uptime: uptime,
            DiskUsedGb: Math.Round(usedGb, 1),
            DiskTotalGb: Math.Round(totalGb, 1));
    }

    private static async Task<TimeSpan> GetUptimeAsync(CancellationToken ct)
    {
        try
        {
            var uptime = await File.ReadAllTextAsync("/proc/uptime", ct);
            var seconds = double.Parse(uptime.Split(' ')[0], System.Globalization.CultureInfo.InvariantCulture);
            return TimeSpan.FromSeconds(seconds);
        }
        catch
        {
            return TimeSpan.Zero;
        }
    }

    private static async Task<(double UsedGb, double TotalGb)> GetDiskSpaceAsync(CancellationToken ct)
    {
        try
        {
            var psi = new System.Diagnostics.ProcessStartInfo("df", "-BG /")
            { 
                RedirectStandardOutput = true,
                UseShellExecute = false
            };
            using var process = System.Diagnostics.Process.Start(psi)!;
            var output = await process.StandardOutput.ReadToEndAsync(ct);
            await process.WaitForExitAsync(ct);

            var lines = output.Split('\n', StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length > 1)
            {
                var parts = lines[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 4)
                {
                    var totalGb = double.Parse(parts[1].TrimEnd('G'), System.Globalization.CultureInfo.InvariantCulture);
                    var usedGb = double.Parse(parts[2].TrimEnd('G'), System.Globalization.CultureInfo.InvariantCulture);
                    return (usedGb, totalGb);
                }
            }
        }
        catch { }

        return (0, 0);
    }
}
