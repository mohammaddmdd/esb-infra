//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Diagnostics.HealthChecks;
//using StackExchange.Redis;
//using System;
//using System.Collections.Generic;
//using System.Text;
//using System.Threading;
//using System.Threading.Tasks;

//namespace Infrastructures.ConnectionPools.Redis
//{
//    public class RedisHealthCheck : IHealthCheck
//    {
//        private readonly IConnectionMultiplexer _connectionMultiplexer;
//        private readonly IConfiguration _config;

//        public RedisHealthCheck(IConnectionMultiplexer connectionMultiplexer, IConfiguration config)
//        {
//            _connectionMultiplexer = connectionMultiplexer;
//            _config = config;
//        }

//        //services.AddHealthChecks().AddCheck<RedisHealthCheck>("RedisConnectionCheck");
//        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
//        {
//            try
//            {
//                foreach (var endPoint in _connectionMultiplexer.GetEndPoints(configuredOnly: true))
//                {
//                    var server = _connectionMultiplexer.GetServer(endPoint);

//                    if (server.ServerType != ServerType.Cluster)
//                    {
//                        await _connectionMultiplexer.GetDatabase().PingAsync();
//                        await server.PingAsync();
//                    }
//                    else
//                    {
//                        var clusterInfo = await server.ExecuteAsync("CLUSTER", "INFO");

//                        if (clusterInfo is object && !clusterInfo.IsNull)
//                        {
//                            if (!clusterInfo.ToString()!.Contains("cluster_state:ok"))
//                            {
//                                return new HealthCheckResult(context.Registration.FailureStatus, description: $"CLUSTER is not is healthy for endpoint {endPoint}");
//                            }
//                        }
//                        else
//                        {
//                            return new HealthCheckResult(context.Registration.FailureStatus, description: $"CLUSTER unhealthy for endpoint {endPoint}");
//                        }
//                    }
//                }

//                return HealthCheckResult.Healthy();
//            }
//            catch (Exception ex)
//            {
//                return new HealthCheckResult(context.Registration.FailureStatus, exception: ex);
//            }
//        }
//    }
//}