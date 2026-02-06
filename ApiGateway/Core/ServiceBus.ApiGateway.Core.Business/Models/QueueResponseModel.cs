using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public class QueueResponseModel: IQueueResponseModel
    {
        public QueueResponseModel()
        {
        }

        public QueueResponseModel(bool isSuccess , object body=null)
        {
            IsSuccess = isSuccess;
            Body = body?.ToSafeJson();
        }

        public QueueResponseModel(QueueResponseState state,long responseTime)
        {
            State = state;
            ProxyResponseTime = responseTime;
        }

        public QueueResponseModel(QueueResponseState state, long responseTime, string proxyIp)
        {
            State = state;
            ProxyResponseTime = responseTime;
            ProxyIP = proxyIp;
        }

        public bool IsSuccess { get; set; }
        public string Body { get; set; }
        public long ProxyResponseTime { get; set; }
        public long EsbResponseTime { get; set; }
        public QueueResponseState State { get; set; } = QueueResponseState.Success;
        public string ProxyIP { get; set; }

        public static QueueResponseModel CreateModel(bool isSuccess=false, object body = null, long responseTime=0, string proxyIp = "")
        {
            return new QueueResponseModel {IsSuccess=isSuccess, Body = body?.ToSafeJson(), ProxyResponseTime = responseTime, ProxyIP = proxyIp};
        }

        public static QueueResponseModel CreateSuccessModel(object body=null)
        {
            return new QueueResponseModel(true, body);
        }

        public static QueueResponseModel CreateFailedModel(long proxyResponseTime, QueueResponseState state=QueueResponseState.Success, string proxyIp = "")
        {
            return new QueueResponseModel(state,proxyResponseTime, proxyIp);
        }
    }
}
