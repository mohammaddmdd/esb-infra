using Mediator.In.Core.TransferPaya.Start.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;
using Mediator.In.Core.TransferPaya.Start.Helpers;
using Newtonsoft.Json.Linq;

namespace Mediator.In.Core.TransferPaya.Start
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-DoNotCheckPod", out var doNotCheckPodValue);
                bool doNotCheckPod = hasStaticValue && doNotCheckPodValue
                    .ToSafeBool();
                if (doNotCheckPod)
                {
                    var podToken = dispatcherMessage.RequestHeaders.Where(requestHeader => requestHeader.Key.Contains("BusinessToken", StringComparison.OrdinalIgnoreCase)).AnyNotNull() ? dispatcherMessage.RequestHeaders["BusinessToken"].FirstOrDefault() : null;
                    dispatcherMessage.SetExtraValue("PodBusinessToken", podToken);
                    dispatcherMessage.IsPreMediationStep = true;
                    return;
                }

                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validation.ValidateRequest(inputRequestModel);
                if (Validation.CheckInputIsPod(dispatcherMessage, inputRequestModel.SourceDepNum))
                {
                    logger.LogInformation("CompleteSettlement Service called");
                    var sourceDepositType = dispatcherMessage.GetExtraValue<string>("DepositeType");
                    logger.LogDebug("SourceDepNum is pod and type is:" + sourceDepositType);
                    var podToken = dispatcherMessage.RequestHeaders.Where(requestHeader => requestHeader.Key.Contains("BusinessToken", StringComparison.OrdinalIgnoreCase)).AnyNotNull() ? dispatcherMessage.RequestHeaders["BusinessToken"].FirstOrDefault() : null;
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.CompleteSettlementRequestCreate(inputRequestModel, sourceDepositType, podToken);
                    dispatcherMessage.EndPointModel.EndPointUri += "poddgt/completeSettlement";
                    dispatcherMessage.SetExtraValue("ServiceCallName", "CompleteSettlement");
                }
                else if (inputRequestModel.DestinationIban.Contains(".") && Validation.CheckInputIsPod(dispatcherMessage, inputRequestModel.DestinationIban))
                {
                    logger.LogInformation("InquiryPodAccount Service called");
                    logger.LogDebug("DestinationIban is pod");
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.InquiryPodAccountRequestCreate(inputRequestModel);
                    dispatcherMessage.EndPointModel.EndPointUri += "pod/InquiryPodAccount";
                    dispatcherMessage.SetExtraValue("ServiceCallName", "InquiryPodAccount");

                }
                else
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.TransferPayaRequest");
                    logger.LogDebug("Source and destination are not pod and request sent to core");
                }
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var serviceCallName = dispatcherMessage.GetExtraValue<string>("ServiceCallName");
                if (serviceCallName == "InquiryPodAccount")
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<InquiryPodAccountResponseModel>();
                    if (responseModel != null && responseModel.RsCode == 1)
                    {
                        var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<JObject>();

                        var selectToken = inputRequestModel.SelectToken("DestinationIban");
                        selectToken.Replace(JToken.FromObject(responseModel.ResultData?.PodAccount?.Sheba));

                        dispatcherMessage.SetExtraValue("PayaTransferRequest", inputRequestModel.ToSafeJson());
                        dispatcherMessage.SetExtraValue("IsShaparakRequest", false);
                    }
                    else
                    {
                        dispatcherMessage.EndPointResponse = InquiryPodAccountResponseModel.Create(responseModel);
                        dispatcherMessage.FlowState = false;
                    }
                }
                else
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<CompleteSettlementResponseModel>();
                    if (responseModel != null && responseModel.RsCode == 1)
                        dispatcherMessage.EndPointResponse = ResultModel.CreateSuccessResult(responseModel);

                    else
                        dispatcherMessage.EndPointResponse = ResultModel.CreateUnsuccessResult(responseModel);


                    dispatcherMessage.FlowState = false;
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
