using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Cms.CardHolderAuthenticationCheckCardInfo
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var status = dispatcherMessage.GetExtraValue<string>("CardInformation").JsonDeserialize<PreviousStepResponse>();
                var mobile = dispatcherMessage.GetExtraValue<string>("MobileNumber");
                var isShaparakReq = dispatcherMessage.MediatorNamespaces.Contains("Mediator.Shaparak.CardHolderAuthenticationStart");

                if (status.RsCode != 1 || string.IsNullOrEmpty(mobile))
                {
                    var reqModel = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq").JsonDeserialize<GeneralRequestModel>();
                    if (isShaparakReq)
                        dispatcherMessage.EndPointResponse = ShaparakResponse.SetFailedModel(reqModel,reqModel.CardNumber, ShaparkErrorCode.LackOfData, "sourcePAN", "Absence of the mentioned data").ToJson();
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1675);
                        dispatcherMessage.EndPointResponse = new
                        {
                            IsSuccess = false,
                            message.RsCode,
                            Message = message.FaMessage
                        }.ToJson();
                    }
                    
                    dispatcherMessage.FlowState = false;
                }
                else
                {
                    var nid = dispatcherMessage.GetExtraValue<string>("NationalCode");
                    if (string.IsNullOrEmpty(nid))
                    {
                        var reqModel = dispatcherMessage.GetExtraValue<string>("CardHolderAuthReq").JsonDeserialize<GeneralRequestModel>();
                        var isMatchMobile = mobile == reqModel.MobileNumber;

                        if (isShaparakReq)
                        {
                            if (isMatchMobile)
                                dispatcherMessage.EndPointResponse = ShaparakResponse.SetSuccessModel(reqModel).ToJson();
                            else
                                dispatcherMessage.EndPointResponse = ShaparakResponse.SetFailedModel(reqModel,reqModel.MobileNumber, ShaparkErrorCode.LackOfServiceAccess, "cellphoneNumber", "The information sent does not match").ToJson();
                        }
                        else
                        {
                            var message = isMatchMobile ? await requestManager.GetResultMessageByRsCode(1) : await requestManager.GetResultMessageByRsCode(1736);
                            dispatcherMessage.EndPointResponse = GeneralResponseModel.Set(message, reqModel).ToJson();
                        }

                        dispatcherMessage.FlowState = false;
                    }
                    else
                    {
                        dispatcherMessage.SetExtraValue("NationalId", nid);
                        dispatcherMessage.IsPreMediationStep = true;
                    }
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
