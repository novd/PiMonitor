namespace PiMonitor.Api.src.Features.GetStaticMetrics;

public static class GetStaticMetricsEndpoint
{
    public static IEndpointRouteBuilder MapGetStaticMetrics(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/static-metrics", Handle)
           .WithName("GetStaticMetrics");
        return app;
    }

    private static async Task<IResult> Handle(GetStaticMetricsUseCase useCase, CancellationToken ct)
    {
        var response = await useCase.Execute(ct);
        return Results.Ok(response);
    }
}