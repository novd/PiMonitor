using System.Globalization;
using System.Text.RegularExpressions;

namespace PiMonitor.Api.src.Features.GetLive.Infrastructure.PiHost;

internal sealed class ProcFsReader
{
    public static async Task<CpuTimes> ReadCpuAsync(CancellationToken ct)
    {
        var line = await ReadFirstLineAsync("/proc/stat", ct);
        // cpu  <user> <nice> <system> <idle> <iowait> <irq> <softirq> ...
        var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        double Get(int i) => double.Parse(parts[i], CultureInfo.InvariantCulture);
        return new CpuTimes(
            User: Get(1), Nice: Get(2), System: Get(3), Idle: Get(4),
            Iowait: parts.Length > 5 ? Get(5) : 0,
            Irq: parts.Length > 6 ? Get(6) : 0,
            SoftIrq: parts.Length > 7 ? Get(7) : 0);
    }

    public async Task<MemInfo> ReadMemAsync(CancellationToken ct)
    {
        string[] lines = await File.ReadAllLinesAsync("/proc/meminfo", ct);
        long total = 0, available = 0;
        foreach (var l in lines)
        {
            if (l.StartsWith("MemTotal:")) total = ParseKb(l);
            else if (l.StartsWith("MemAvailable:")) available = ParseKb(l);
        }
        return new MemInfo(total, available);

        static long ParseKb(string line)
        {
            var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return long.Parse(parts[1], CultureInfo.InvariantCulture);
        }
    }

    public async Task<double?> TryReadTempCAsync(string path, CancellationToken ct)
    {
        try
        {
            var raw = (await File.ReadAllTextAsync(path, ct)).Trim();
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return Math.Round(v / 1000.0, 1);
        }
        catch { }
        return null;
    }

    public async Task<double?> TryReadGpuTempCAsync(CancellationToken ct)
    {
        const string vcgencmd = "/usr/bin/vcgencmd";
        if (File.Exists(vcgencmd))
        {
            try
            {
                var psi = new System.Diagnostics.ProcessStartInfo(vcgencmd, "measure_temp")
                { RedirectStandardOutput = true };
                using var p = System.Diagnostics.Process.Start(psi)!;
                var output = await p.StandardOutput.ReadToEndAsync(ct);
                await p.WaitForExitAsync(ct);
                var m = Regex.Match(output, @"temp=(?<v>[\d\.]+)");
                if (m.Success && double.TryParse(m.Groups["v"].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                    return v;
            }
            catch { }
        }
        return await TryReadTempCAsync("/sys/class/thermal/thermal_zone1/temp", ct);
    }

    private static async Task<string> ReadFirstLineAsync(string path, CancellationToken ct)
    {
        using var fs = File.OpenRead(path);
        using var sr = new StreamReader(fs);
        return await sr.ReadLineAsync() ?? string.Empty;
    }
}

