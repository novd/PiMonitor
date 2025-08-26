using PiMonitor.Api.src.Api.Composition;
using PiMonitor.Api.src.Features.GetLive;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseKestrel(o =>
{
    o.AddServerHeader = false;
    o.Limits.KeepAliveTimeout = TimeSpan.FromMinutes(30); // d³ugie SSE
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("PiMonitorFE", p =>
        p.AllowAnyOrigin()
         .AllowAnyHeader()
         .AllowAnyMethod()
         .SetIsOriginAllowedToAllowWildcardSubdomains());
});

builder.Services.AddLiveMetrics(builder.Environment);

var app = builder.Build();
app.UseCors("PiMonitorFE");

app.UseMinimalProblemDetails(app.Environment.IsDevelopment());

app.MapGet("/api/health", () => Results.Ok("healthy")).ExcludeFromDescription();
app.MapGetLive();

app.Run();
