using PiMonitor.Api.src.Features.GetLive;
using PiMonitor.Api.src.Features.GetLive.Infrastructure;
using PiMonitor.Api.src.Features.GetLive.Infrastructure.PiHost;
using PiMonitor.Api.src.Features.GetLive.Infrastructure.WinHost;
using System.Runtime.InteropServices;

namespace PiMonitor.Api.src.Api.Composition
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddLiveMetrics(this IServiceCollection services, IHostEnvironment env)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                services.AddSingleton<IHostMetricsProvider, WindowsHostMetricsProvider>();
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                services.AddSingleton<IHostMetricsProvider, PiHostMetricsProvider>();
            }
            else
            {
                services.AddSingleton<IHostMetricsProvider, DevHostMetricsProvider>();
            }

            services.AddSingleton<GetLiveUseCase>();
            return services;
        }
    }
}
