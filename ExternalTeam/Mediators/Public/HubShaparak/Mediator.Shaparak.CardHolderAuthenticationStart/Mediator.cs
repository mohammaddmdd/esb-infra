using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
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
                var content = dispatcherMessage.BodyBytes.ConvertToString();
                var requestModelParams = content.JsonDeserialize<Dictionary<string, object>>();
                var expectedParams = new Dictionary<string, string>()
                {
                    {"trackingNumber", "String"},
                    {"cellphoneNumber","String"},
                    {"sourcePAN","String"}
                };
                var unknownParams = requestModelParams.Keys.Except(expectedParams.Keys).ToList();

                if (unknownParams.Any())
                    throw new Exception("Unknown parameters :" + string.Join(",", unknownParams));

                var differentDataType = requestModelParams.Where(x => x.Value != null && expectedParams[x.Key] != x.Value?.GetType().Name)
                    .ToDictionary(x => x.Key, x => x.Value);

                if (differentDataType.Any())
                    throw new Exception("Invalid data type :" + string.Join(", ", differentDataType.Keys));


                var shaparakReqModel = content.JsonDeserialize<ShaparakRequestModel>();
                var req = shaparakReqModel.Validate(dispatcherMessage);
                if (req.IsBadRequest)
                    dispatcherMessage.EndPointResponse = ShaparakResponse.SetFailedModel(shaparakReqModel, req.errorList).ToJson();
                else
                {
                    dispatcherMessage.IsPreMediationStep = true;
                    dispatcherMessage.SetExtraValue("CardHolderAuthReq", GeneralRequestModel.Set(shaparakReqModel).ToJson());
                }
                dispatcherMessage.SetExtraValue("NoCheckFlowState", true);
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
