using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.In.CIF.IssueDocument.Start.Common;

namespace Mediator.In.CIF.IssueDocument.Start
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                await Helper.CreateIssueModel(dispatcherMessage, requestManager);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException mex)
            {
                throw mex;
            }

            catch (Exception ex)
            {

                logger.MediatorInFlowCatch("UnhanledInflowException", ex);
                var message = await requestManager.GetResultMessageByRsCode(0);
                message.EnMessage = "UNSUCCESSFUL";
                dispatcherMessage.EndPointResponse = Helper.FillFailedResponse(message.EnMessage);
                dispatcherMessage.ContentType = "application/xml";
            }
        }
    }
}