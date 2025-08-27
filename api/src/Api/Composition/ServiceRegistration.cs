using PiMonitor.Api.src.Features.GetLive;
using PiMonitor.Api.src.Features.GetStaticMetrics;
using PiMonitor.Api.src.Common.Infrastructure.HostMetrics;
using PiMonitor.Api.src.Common.Infrastructure.HostMetrics.PiHost;

namespace PiMonitor.Api.src.Api.Composition
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddLiveMetrics(this IServiceCollection services, IHostEnvironment env)
        {
            if (env.IsProduction())
            {
                services.AddSingleton<IHostMetricsProvider, PiHostMetricsProvider>();
            }
            else
            {
                services.AddSingleton<IHostMetricsProvider, DevHostMetricsProvider>();
            }

            services.AddSingleton<GetLiveUseCase>();
            services.AddSingleton<GetStaticMetricsUseCase>();
            return services;
        }
    }
}
