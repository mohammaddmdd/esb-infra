using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Core.CardHolderAuthenticationCheckCustomerInfo
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var status = dispatcherMessage.GetExtraValue<string>("CustomerInformation").JsonDeserialize<PreviousStepResponse>();
                var customerNumber = dispatcherMessage.GetExtraValue<string>("CustomerNumber");
                var nationalId = dispatcherMessage.GetExtraValue<string>("NationalId");

                if (status.RsCode != 1 || string.IsNullOrEmpty(customerNumber))
                {
                    var reqModel = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq").JsonDeserialize<GeneralRequestModel>();
                    reqModel.NationalId = nationalId;

                    var mobile = dispatcherMessage.GetExtraValue<string>("MobileNumber");
                    var isMatchMobile = mobile == reqModel.MobileNumber;

                    var isShaparakReq = dispatcherMessage.MediatorNamespaces.Contains("Mediator.Shaparak.CardHolderAuthenticationStart");

                    if (isShaparakReq)
                        dispatcherMessage.EndPointResponse = isMatchMobile ?
                            ShaparakResponse.SetSuccessModel(reqModel).ToJson() :
                            ShaparakResponse.SetFailedModel(reqModel, ShaparkErrorCode.LackOfServiceAccess, "cellphoneNumber", "The information sent does not match").ToJson();
                    else
                        dispatcherMessage.EndPointResponse = GeneralResponseModel.Set(await requestManager.GetResultMessageByRsCode(isMatchMobile ? 1 : 1736), reqModel).ToJson();

                    dispatcherMessage.FlowState = false;
                }
                else
                    dispatcherMessage.IsPreMediationStep = true;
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
