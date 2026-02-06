using Mediator.In.Core.SearchPayaDetails.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Core.SearchPayaDetails
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                if (isNewPayaSystem)
                {
                    //dispatcherMessage.ModuleApiSteps.First(step => step.NameSpace == dispatcherMessage.MediatorNamespace).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.ModuleApiSteps.First(step => step.NameSpace.ToUpper() == dispatcherMessage.GetMediatorName()).MediatorStepKind = MediatorStepKind.SelfCallEsb;
                    dispatcherMessage.EndPointModel.EndPointUri = "http://localhost:12000/Paya/SearchDetails";

                    var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    dispatcherMessage.SecondaryBodyBytes = requestItem.ToSafeJson().ConvertToBytes();
                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    var requestItem = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                    if (!string.IsNullOrEmpty(requestItem.TransactionId))
                    {
                        var kind = dispatcherMessage.GetExtraValue<string>("TransactionKind");

                        TransactionKind transactionKind = TransactionKind.Paya;

                        if (!string.IsNullOrEmpty(kind))
                        {
                            if (Enum.TryParse(kind, out TransactionKind trankind))
                            {
                                transactionKind = trankind;
                            }
                        }

                        var trxResult = await requestManager.GetRequestTransactionId(dispatcherMessage, requestItem.TransactionId, transactionKind);
                        if (trxResult.IsSuccess)
                            requestItem.TransactionId = trxResult.RequestTransactionId;
                        else
                            throw new MediatorException("Error in Get RequestTrxId", trxResult.RsCode);
                    }

                    OutputRequestModel.GenerateXmlRequest(dispatcherMessage, requestItem);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isNewPayaSystem = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewPayaSystem", out var value) && value.ToSafeBool();
                if (!isNewPayaSystem)
                {
                    dynamic deserializedResult = null;
                    await Policy<dynamic>
                        .Handle<InvalidOperationException>().FallbackAsync(async (cancellationToken) => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                        .ExecuteAsync(async () => deserializedResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<SearchACHReturnResult>());

                    string endpointResponse;
                    if (deserializedResult is SearchACHReturnResult responseModel)
                    {
                        Message message;
                        if (responseModel.AchDetailsVOS?.SearchAchDetailsVOs != null && responseModel.AchDetailsVOS.SearchAchDetailsVOs.Any())
                        {
                            message = await requestManager.GetResultMessageByRsCode(1);
                            endpointResponse = ResultModel.Set(true, message.FaMessage, message.RsCode, responseModel.AchDetailsVOS.SearchAchDetailsVOs);
                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode(1122);
                            message.FaMessage = string.IsNullOrEmpty(responseModel.ErrorMessage) ? message.FaMessage : responseModel.ErrorMessage;
                            endpointResponse = ResultModel.Set(false, message.FaMessage, message.RsCode);
                        }
                    }
                    else
                    {
                        var result = deserializedResult as GeneralVO;
                        var message = await requestManager.GetThirdPartyResultMessages("Core", result?.rsCode);
                        message.FaMessage = string.IsNullOrEmpty(result.errorMessage) ? message.FaMessage : result.errorMessage;
                        endpointResponse = ResultModel.Set(false, string.IsNullOrWhiteSpace(result.errorMessage) ? message.FaMessage : result.errorMessage, message.RsCode);
                    }
                    dispatcherMessage.EndPointResponse = endpointResponse;
                    dispatcherMessage.ContentType = "application/json";

                    if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                    {
                        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                        dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Core.InquiaryFinalTrxStatus.End");
                    }
                }
                else
                {
                    dispatcherMessage.ContentType = "application/json";

                    if (dispatcherMessage.GetExtraValue<bool>("CommingFromInquiry"))
                    {
                        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
                        var hasNewPayaHeader = dispatcherMessage.ResponseHeaders.TryGetValue("IsFromNewPaya", out string[] val);
                        dispatcherMessage.SetExtraValue("FromNewPaya", hasNewPayaHeader && val.FirstOrDefault().ToSafeBool()); 

                    }

                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}