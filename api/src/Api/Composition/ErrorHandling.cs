using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace PiMonitor.Api.src.Api.Composition
{
    public static class ErrorHandling
    {
        public static IApplicationBuilder UseMinimalProblemDetails(this IApplicationBuilder app, bool includeDetails)
        {
            app.UseExceptionHandler(a =>
            {
                a.Run(async context =>
                {
                    var ex = context.Features.Get<IExceptionHandlerFeature>()?.Error;

                    var problem = new ProblemDetails
                    {
                        Status = StatusCodes.Status500InternalServerError,
                        Title = "Unhandled server error",
                        Detail = includeDetails ? ex?.ToString() : null
                    };

                    context.Response.StatusCode = problem.Status!.Value;
                    context.Response.ContentType = "application/problem+json";
                    await context.Response.WriteAsJsonAsync(problem);
                });
            });
            return app;
        }
    }
}
