using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace MicroShop.ServiceDefaults;

public static class HealthEndpointExtensions
{
    /// <summary>
    /// /health/live  - the process is up (no dependency checks; Kubernetes liveness probe).
    /// /health/ready - dependencies registered with the "ready" tag are reachable (Kubernetes readiness probe).
    /// </summary>
    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });
        app.MapHealthChecks("/health/ready", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("ready"),
        });
        return app;
    }
}