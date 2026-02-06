
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueResponseModel
    {
        bool IsSuccess { get; set; }
        string Body { get; set; }
        long ProxyResponseTime { get; set; }
        long EsbResponseTime { get; set; }
        QueueResponseState State { get; set; }
        public string ProxyIP { get; set; }
    }
}
