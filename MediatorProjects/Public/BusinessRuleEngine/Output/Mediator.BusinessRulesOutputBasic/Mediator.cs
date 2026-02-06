using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.BusinessRulesOutputBasic
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var reqModel = dispatcherMessage.Body.JsonDeserialize<RuleEngineOutputMediatorModel>();
            try
            {
                var jsonObject = JsonXmlPathReader.GetNewJsonByPathSelectorFromJson(reqModel.OriginalResponseBody, reqModel.Items, reqModel.IsBlackList, logger);
                if (jsonObject.IsSuccess)
                    dispatcherMessage.EndPointResponse = jsonObject.Result;
                else
                    throw new Exception("JsonXmlPathReaderHelper UnSuccess");
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, ex.Message);
                CreateFailedResponse(dispatcherMessage, reqModel);
            }
        }

        private void CreateFailedResponse(DispatcherMessage dispatcherMessage, RuleEngineOutputMediatorModel reqModel)
        {
            dispatcherMessage.EndPointResponse = reqModel.GeneralError;
            dispatcherMessage.IsSuccessStatusCode = false;
            if (reqModel.ErrorStatusCode != null)
                dispatcherMessage.StatusCode = (HttpStatusCode)reqModel.ErrorStatusCode;
            else
                dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
        }
    }
}
