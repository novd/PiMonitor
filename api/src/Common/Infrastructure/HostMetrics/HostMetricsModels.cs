namespace PiMonitor.Api.src.Common.Infrastructure.HostMetrics;

public sealed record LiveMetrics(
    DateTimeOffset Timestamp,
    double CpuTotal,
    double RamUsedMb,
    double RamTotalMb,
    double RamUsedPercent,
    double? CpuTempCelsius);

public sealed record StaticMetrics(
    TimeSpan Uptime,
    double DiskUsedGb,
    double DiskTotalGb);