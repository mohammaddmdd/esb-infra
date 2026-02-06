using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Shaparak.CardHolderAuthenticationEnd
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");
                var customerTypeStr = dispatcherMessage.GetExtraValue<string>("CustomerType");
                var reqModel = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq").JsonDeserialize<GeneralRequestModel>();
                var mobile = dispatcherMessage.GetExtraValue<string>("MobileNumber");
                var isMatchMobile = mobile == reqModel.MobileNumber;

                reqModel.NationalId = nationalId;
                if (Enum.TryParse(customerTypeStr, out CustomerType customerType) && customerType != CustomerType.ForeignLegalCustomer)
                    reqModel.CustomerType = customerType;
                dispatcherMessage.EndPointResponse = isMatchMobile?
                    ShaparakResponse.SetSuccessModel(reqModel).ToJson():
                    ShaparakResponse.SetFailedModel(reqModel, ShaparkErrorCode.LackOfServiceAccess, "cellphoneNumber", "The information sent does not match").ToJson();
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
