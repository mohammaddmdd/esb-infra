using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.CardHolderAuthenticationEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");
                var customerTypeStr = dispatcherMessage.GetExtraValue<string>("CustomerType");
                var mobile = dispatcherMessage.GetExtraValue<string>("MobileNumber");
                var reqModel = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq").JsonDeserialize<GeneralRequestModel>();
                reqModel.NationalId = nationalId;
                var isMatchMobile = mobile == reqModel.MobileNumber;

                if (Enum.TryParse(customerTypeStr, out CustomerType cType))
                    reqModel.CustomerType = cType;

                dispatcherMessage.EndPointResponse = GeneralResponseModel.Set(await requestManager.GetResultMessageByRsCode(isMatchMobile ? 1 : 1736), reqModel).ToJson();

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
