namespace ServiceBus.ApiGateway.Infra.Cache
{
    public class ConnectionPoolConfig
    {
        public int PoolMaxSize { get; set; }
        public int HealthCheckStartTimeInSeconds { get; set; }
        public int HealthCheckPeriodTimeInSeconds { get; set; }
    }
}