namespace PiMonitor.Api.src.Features.GetLive.Infrastructure.WinHost;

public sealed partial class WindowsHostMetricsProvider : IHostMetricsProvider
{
    private long _prevIdle, _prevKernel, _prevUser;
    private bool _hasPrev;

    public Task<LiveSample> GetSnapshotAsync(bool includeIdleBreakdown, CancellationToken ct)
    {
        var cpuPct = ReadCpuPercent();
        var (usedMb, totalMb, usedPct) = ReadMemory();
        var (cpuTemp, gpuTemp) = TryReadTemperatures();

        var sample = new LiveSample(
            Timestamp: DateTimeOffset.UtcNow,
            CpuTotal: Math.Clamp(Math.Round(cpuPct, 2), 0, 100),
            RamUsedMb: Math.Round(usedMb, 1),
            RamTotalMb: Math.Round(totalMb, 1),
            RamUsedPercent: Math.Round(usedPct, 1),
            CpuTempCelsius: cpuTemp,
            GpuTempCelsius: gpuTemp,
            SocTempCelsius: null);

        return Task.FromResult(sample);
    }

    private static bool GetSystemTimes(out long idle, out long kernel, out long user)
    {
        idle = kernel = user = 0;
        if (NativeMethods.GetSystemTimes(out var idleFt, out var kernelFt, out var userFt) == false)
            return false;

        idle = idleFt.ToLong();
        kernel = kernelFt.ToLong();
        user = userFt.ToLong();
        return true;
    }

    private double ReadCpuPercent()
    {
        if (!GetSystemTimes(out var idle, out var kernel, out var user))
            return 0;

        if (!_hasPrev)
        {
            _prevIdle = idle; _prevKernel = kernel; _prevUser = user; _hasPrev = true;
            return 0;
        }

        var idleDelta = idle - _prevIdle;
        var kernelDelta = kernel - _prevKernel;
        var userDelta = user - _prevUser;

        _prevIdle = idle; _prevKernel = kernel; _prevUser = user;

        var total = kernelDelta + userDelta;
        var busy = total - idleDelta;
        if (total <= 0) return 0;

        return (double)busy / total * 100.0;
    }

    private static (double usedMb, double totalMb, double usedPct) ReadMemory()
    {
        var mem = new NativeMethods.MEMORYSTATUSEX();
        if (NativeMethods.GlobalMemoryStatusEx(ref mem) == false)
            return (0, 0, 0);

        var total = (double)mem.ullTotalPhys / (1024 * 1024);
        var avail = (double)mem.ullAvailPhys / (1024 * 1024);
        var used = total - avail;
        var pct = total > 0 ? used / total * 100.0 : 0;

        return (used, total, pct);
    }

    private static (double? cpu, double? gpu) TryReadTemperatures()
    {
#if WINDOWS
        try
        {
            using var searcher = new ManagementObjectSearcher(@"root\WMI", "SELECT * FROM MSAcpi_ThermalZoneTemperature");
            foreach (ManagementObject obj in searcher.Get())
            {
                if (obj["CurrentTemperature"] is uint raw && raw > 0)
                {
                    var celsius = (raw / 10.0) - 273.15;
                    return (Math.Round(celsius, 1), null);
                }
            }
        }
        catch { }
#endif
        return (null, null);
    }
}
