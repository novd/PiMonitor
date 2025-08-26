namespace PiMonitor.Api.src.Features.GetLive.Infrastructure.PiHost;

public sealed class PiHostMetricsProvider : IHostMetricsProvider
{
    private CpuTimes? _lastCpu;
    private readonly ProcFsReader _proc = new();

    public async Task<LiveSample> GetSnapshotAsync(bool _, CancellationToken ct)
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
        var gpuTemp = await _proc.TryReadGpuTempCAsync(ct);

        return new LiveSample(
            Timestamp: DateTimeOffset.UtcNow,
            CpuTotal: Math.Clamp(Math.Round(cpuPercent, 2), 0, 100),
            RamUsedMb: Math.Round(usedMb, 1),
            RamTotalMb: Math.Round(totalMb, 1),
            RamUsedPercent: Math.Round(usedPct, 1),
            CpuTempCelsius: cpuTemp,
            GpuTempCelsius: gpuTemp,
            SocTempCelsius: null);
    }
}
