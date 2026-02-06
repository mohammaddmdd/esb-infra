using Mediator.In.Core.UnBlockAmountForSiagh.Helpers;
using Mediator.In.Core.UnBlockAmountForSiagh.Models;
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

namespace Mediator.In.Core.UnBlockAmountForSiagh
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extraValue = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}"?.ToUpper());
                var inputRequestModel = string.IsNullOrWhiteSpace(extraValue)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>()
                    : extraValue.JsonDeserialize<InputRequestModel>();
                CommonHelper.RequestValidate(inputRequestModel);
                var getTransactionModel = await CommonHelper.AddTransaction(dispatcherMessage, inputRequestModel);
                dispatcherMessage.X_Www_Form_Urlencoded_Content = OutputRequestModel.Create(dispatcherMessage, inputRequestModel, getTransactionModel.RequestTransactionId);
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var responseModel = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>();
                var message = await requestManager.GetThirdPartyResultMessages("Core", responseModel.rsCode);
                if (message.RsCode == 1)
                {
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else
                {
                    if (!string.IsNullOrEmpty(responseModel.errorMessage))
                    {
                        message.FaMessage = responseModel.errorMessage;
                    }

                    dispatcherMessage.ApiOptions.TryGetValue("Esb-In-FlowStateStatusForUnblockBlock", out string flowStateStatus);
                    if (flowStateStatus == "true")
                        dispatcherMessage.FlowState = false;
                    

                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                CommonHelper.UpdateTransaction(dispatcherMessage, responseModel, message);
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}".ToUpper(), dispatcherMessage.EndPointResponse);
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}