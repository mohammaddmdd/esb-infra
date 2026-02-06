using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;

namespace Mediator.Shaparak.CardHolderAuthenticationStart
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var shaparakReqModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<ShaparakRequestModel>();

                var req = shaparakReqModel.Validate();
                if (req.IsBadRequest)
                    dispatcherMessage.EndPointResponse = ShaparakResponseModel.SetFailedModel(shaparakReqModel, req.errorList).ToJson();
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue("CardHolderAuthReq", GeneralRequestModel.Set(shaparakReqModel).ToJson());
                }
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
