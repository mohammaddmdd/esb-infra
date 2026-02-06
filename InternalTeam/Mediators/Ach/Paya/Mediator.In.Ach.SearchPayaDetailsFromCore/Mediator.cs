using Mediator.In.Ach.SearchPayaDetailsFromCore.Helpers;
using Mediator.In.Ach.SearchPayaDetailsFromCore.Models;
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

namespace Mediator.In.Ach.SearchPayaDetailsFromCore
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                //var isStartDateNewPayaSystem = dispatcherMessage.ApiOptions.TryGetValue("ESB-In-StartDateNewPayaSystem", out var startDateNewPayaSystem);
                //if (isStartDateNewPayaSystem &&
                //    !string.IsNullOrEmpty(startDateNewPayaSystem) &&
                //    !string.IsNullOrEmpty(inputRequestModel.FromDate) &&
                //    inputRequestModel.FromDate.ToDateTime() >= startDateNewPayaSystem.ToDateTime() && inputRequestModel.IsRequestOnlyByTransactionId())
                //{
                //    dispatcherMessage.IsPreMediationStep = true;
                //}
                //else
                //{
                    if (inputRequestModel.InquirayPayaWithTransactionId.ToSafeBool())
                    {
                        inputRequestModel.FirstResult = "0";
                        inputRequestModel.MaxResult = "10";
                    }
                    inputRequestModel.Validate();
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel);
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                //}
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
                dynamic deserializeResponse = null;
                await Policy<dynamic>
                    .Handle<InvalidOperationException>()
                    .FallbackAsync(async cancellationToken => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                    .ExecuteAsync(async () => deserializeResponse = await dispatcherMessage.EndPointResponse.XmlDeserialize<ResponseModel>());

                if (deserializeResponse is ResponseModel responseModel)
                {
                    Message message;
                    if (responseModel.AchDetailsVOS?.SearchAchDetailsVOs != null && responseModel.AchDetailsVOS.SearchAchDetailsVOs.Any())
                    {
                        message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                        dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);

                        //IF FLAG IS TRUE GO TO THE FINAL STEP.
                        var globalInputBody = dispatcherMessage.GlobalInputBody.JsonDeserialize<InputRequestModel>();
                        var isRequestOnlyByTransactionId = globalInputBody.IsRequestOnlyByTransactionId();
                        if (isRequestOnlyByTransactionId)
                        {
                            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Ach.SearchPayaDetails.Aggregator");
                        }
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode(1122);
                        if (!string.IsNullOrEmpty(responseModel.errorMessage))
                        {
                            message.FaMessage = responseModel.errorMessage;
                        }
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    }
                }
                else
                {
                    var generalModel = deserializeResponse as GeneralVO;
                    var message = await requestManager.GetThirdPartyResultMessages("Core", generalModel.rsCode);
                    if (!string.IsNullOrEmpty(generalModel.errorMessage))
                    {
                        message.FaMessage = generalModel.errorMessage;
                    }
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}