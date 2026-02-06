namespace ServiceBus.ApiGateway.Infra.HealthChecks.SocketCount
{
    public class SocketCountHealthCheckOptions
    {

        public int MaxCount { get; set; }

        public SocketCountHealthCheckOptions(int maxCount)
        {
            MaxCount = maxCount;
        }
    }

}