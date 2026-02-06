using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Test.ExternalActiveMq
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            dispatcherMessage.IsSyncQueueRequest = true;

            var content = dispatcherMessage.BodyBytes.ConvertToString();
            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                dispatcherMessage.RequestId,
                "CMSActiveMq",
                dispatcherMessage.EndPointModel.EndPointUri,
                content,
                $"organizationIn",
                $"organizationOut",
                false,
               dispatcherMessage.GetRequestTimeout(),
                true,
                QueueRequestReadWrite.TextMessage,
                AcknowledgementMode.ClientAcknowledge,
                "admin",
                "admin",
                consumerConcurrentCount:6);

            var t = dispatcherMessage.QueueRequest.ReadWriteMode;

            dispatcherMessage.QueueRequest.properties = new List<Tuple<ActiveMqPropertyType, string, object>>();
            dispatcherMessage.QueueRequest.properties.Add(new Tuple<ActiveMqPropertyType, string, object>(ActiveMqPropertyType.String, "method", "getOrganizations"));
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            logger.LogInformation(dispatcherMessage.EndPointResponse);
        }
    }
}
