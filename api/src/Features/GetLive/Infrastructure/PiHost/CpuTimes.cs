namespace PiMonitor.Api.src.Features.GetLive.Infrastructure.PiHost;

internal sealed record CpuTimes(double User, double Nice, double System, double Idle, double Iowait, double Irq, double SoftIrq)
{
    public double Total => User + Nice + System + Idle + Iowait + Irq + SoftIrq;
}

