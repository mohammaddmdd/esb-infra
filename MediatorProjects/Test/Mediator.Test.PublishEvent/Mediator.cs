using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace Mediator.EventBus.TestKafka
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = new RequestModel()
                {
                    producerCode = "BI",
                    amount = 1000,
                    dateTime = DateTime.Now,
                    eventUid = "245wdss445-4125-wdser-seddde100",
                    fromAccountNumber = "111",
                    responseTopic = null,
                    version = 1,
                    tags = new string[] { "test1", "test2" },
                    toAccountNumber = "222"
                };


                await requestManager.PublishEventMessage("10.100.8.88:9092,10.100.8.89:9092,10.100.8.90:9092", "corridor-ehsan", request.ToJson(), "ehsan", "1");

                dispatcherMessage.EndPointResponse = new { RsCode = 1, IsSuccess = true }.ToJson();
                dispatcherMessage.FlowState = false;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "PublishError");
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
        }
    }

    public class RequestModel
    {

        //@JsonProperty(required = true)
        public string producerCode { get; set; }
        //@JsonProperty
        public string responseTopic { get; set; }
        //@JsonProperty(required = true)
        public string eventUid { get; set; }
        //@JsonProperty
        public string[] tags { get; set; }
        //@JsonProperty(required = true)
        public DateTime dateTime { get; set; }
        //@JsonProperty(required = true)
        public int version { get; set; }
        public float amount { get; set; }

        public string fromAccountNumber { get; set; }

        public string toAccountNumber { get; set; }

    }
}
