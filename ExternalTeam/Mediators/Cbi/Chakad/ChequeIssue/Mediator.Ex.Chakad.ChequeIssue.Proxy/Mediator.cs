using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Ex.Chakad.ChequeIssue.Proxy.Models;
using Mediator.Ex.Chakad.ChequeIssue.Proxy.Shared;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;

namespace Mediator.Ex.Chakad.ChequeIssue.Proxy
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var endPointUri = inputRequest.IsPod ? dispatcherMessage.ApiOptions[MediatorConst.ModernChequeIssueSync] : dispatcherMessage.ApiOptions[MediatorConst.ModernChequeIssueAsync];

                dispatcherMessage.SetEndPoint(endPointUri, true);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }        
    }
}