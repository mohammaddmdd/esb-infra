namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
    public class Endpoint
    {
        public EsbRequestDelegate MyRequestDelegate { get; internal set; }
        public string DisplayName { get; set; }
    }
}
