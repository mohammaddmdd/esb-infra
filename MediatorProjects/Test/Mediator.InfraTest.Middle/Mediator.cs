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

namespace Mediator.InfraTest.Middle
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var body = dispatcherMessage.GetExtraValue<byte[]>("Test");
            dispatcherMessage.RequestHeaders.Add("Middle", new string[] { "Test - Index - 1" });

            dispatcherMessage.SetExtraValue("Middle", body);

            dispatcherMessage.IsPreMediationStep = true;
        }
    }
}
