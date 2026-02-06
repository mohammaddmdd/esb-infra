using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.HealthChecks.SocketCount
{
    public class SocketCountHealthCheck : IHealthCheck
    {
        private readonly SocketCountHealthCheckOptions options;

        public SocketCountHealthCheck(SocketCountHealthCheckOptions options)
        {
            this.options = options;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
        {
            var result = await GetCheckResult(context, cancellationToken);
            return result;
        }


        private async Task<HealthCheckResult> GetCheckResult(HealthCheckContext context, CancellationToken cancellationToken = default(CancellationToken))
        {
            try
            {
                long result = IPGlobalProperties.GetIPGlobalProperties()
                                                .GetTcpIPv4Statistics()
                                                .CurrentConnections;
                IPGlobalProperties properties = IPGlobalProperties.GetIPGlobalProperties();
                TcpStatistics tcpstat = properties.GetTcpIPv4Statistics();

                var status = result > options.MaxCount ? context.Registration.FailureStatus : HealthStatus.Healthy;
                var data = new Dictionary<string, object>()
                {
                    { "Count", result},
                };

                return await Task.FromResult(new HealthCheckResult(status, description: "Established or Close-wait count must be less "+ options.MaxCount.ToString(), data: data));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(new HealthCheckResult(context.Registration.FailureStatus, exception: ex));
            }
        }

    }

}


