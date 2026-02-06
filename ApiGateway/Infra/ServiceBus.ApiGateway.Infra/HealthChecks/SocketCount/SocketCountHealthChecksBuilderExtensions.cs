using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Infra.HealthChecks.SocketCount
{
    public static class SocketCountHealthChecksBuilderExtensions
    {
        const string SocketCount_Name = "socketcount";
        public static IHealthChecksBuilder AddSocketCountHealthCheck(this IHealthChecksBuilder builder, SocketCountHealthCheckOptions setup, string name = default(string), HealthStatus? failureStatus = default(HealthStatus) , IEnumerable<string> tags = default(IEnumerable<string>))
        {
            return builder.Add(new HealthCheckRegistration(
               name ?? SocketCount_Name,
               sp => new SocketCountHealthCheck(setup),
               failureStatus,
               tags));
        }

    }
}