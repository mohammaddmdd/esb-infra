using Apache.NMS;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Mediator.Test.ExternalActiveMqSwitch.Reverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.IsSyncQueueRequest = true;

            var transactionDate = dispatcherMessage.GetExtraValue<string>("TransactionDate");
            var model = new RequestModel(transactionDate).ToXML();

            dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                dispatcherMessage.RequestId,
                "ActiveMqSwitch",
                //"ActiveMqSwitch2",
                dispatcherMessage.EndPointModel.EndPointUri,
                model,
                $"ESBTPOut",
                $"ESBTPIn",
                false,
               dispatcherMessage.GetRequestTimeout(),
                true,
                QueueRequestReadWrite.TextMessage,
                AcknowledgementMode.ClientAcknowledge,
                "admin",
                "admin"
                );

            var t = dispatcherMessage.QueueRequest.ReadWriteMode;

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            logger.LogInformation(dispatcherMessage.EndPointResponse);
        }
    }
}