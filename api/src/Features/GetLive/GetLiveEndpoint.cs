namespace PiMonitor.Api.src.Features.GetLive;
public static class GetLiveEndpoint
{
    public static IEndpointRouteBuilder MapGetLive(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/live", Handle)
           .WithName("GetLive");
        return app;
    }

    private static async Task<IResult> Handle(HttpContext httpContext, GetLiveUseCase useCase, [AsParameters] GetLiveRequest query, CancellationToken ct)
    {
        httpContext.Response.Headers.CacheControl = "no-cache";
        httpContext.Response.Headers.Connection = "keep-alive";
        httpContext.Response.Headers.Append("X-Accel-Buffering", "no");
        httpContext.Response.ContentType = "text/event-stream";

        try
        {
            await httpContext.Response.WriteAsync("retry: 2000\n\n", ct);

            int i = 0;
            await foreach (var sample in useCase.Execute(query, ct))
            {
                if (ct.IsCancellationRequested)
                    break;

                var chunk = LiveSse.FormatEvent(sample, "sample", id: (++i).ToString());
                await httpContext.Response.WriteAsync(chunk);
                await httpContext.Response.Body.FlushAsync();
            }
        }
        catch (OperationCanceledException)
        {
            // Ignore
        }
        return Results.Empty;

    }
}
