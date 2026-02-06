using Mediator.Ex.Pod.InquiryPodAccount.Helpers;
using Mediator.Ex.Pod.InquiryPodAccount.Models;
using Mediator.Ex.Pod.InquiryPodAccount.Shared;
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
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.Ex.Pod.InquiryPodAccount
{
    /// <summary>
    /// ESBDGT-215 , ESBDGT-856
    /// سرویس استعلام سپرده پاد
    /// Successful Conditions : response.HasError = false
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var inputRequest = SetInputRequest(dispatcherMessage);
                inputRequest.Validate();

                if (inputRequest.HasOnlyOneValidProp())
                {
                    string token = string.IsNullOrWhiteSpace(inputRequest.Token) ?
                        dispatcherMessage.ApiOptions[ConstVariables.ValueToken] : inputRequest.Token;

                    var headers = new Dictionary<string, string>
                    {
                        { ConstVariables.KeyToken, token },
                        { ConstVariables.KeyTokenIssuer, dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer] }
                    };
                    HeadersHelper.AddHeaders(dispatcherMessage, headers);
                    dispatcherMessage.HttpMethod = HttpMethodType.Get;
                    dispatcherMessage.ContentType = ConstVariables.ContentTypeTextPlain;
                    dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);

                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.NumberOfParametersExeeded);
                    var resultModelOnInflow = Result.Create(message).ToSafeJson();
                    SetExtraValue(dispatcherMessage, resultModelOnInflow);
                    dispatcherMessage.EndPointResponse = resultModelOnInflow;

                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true) ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                    await requestManager.GetThirdPartyResultMessages(ConstVariables.PodMessageSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message;

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                var resultModelOnOutFlow = Result.Create(message, response).ToSafeJson();
                SetExtraValue(dispatcherMessage, resultModelOnOutFlow);
                dispatcherMessage.EndPointResponse = resultModelOnOutFlow;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
        private InputRequest SetInputRequest(DispatcherMessage dispatcherMessage)
        {
            InputRequest inputRequest;
            string extraValue = dispatcherMessage.GetExtraValue<string>(ConstVariables.KeyNameGetExtra);
            if (!string.IsNullOrWhiteSpace(extraValue))
            {
                inputRequest = extraValue.JsonDeserialize<InputRequest>();
            }
            else
            {
                inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
            }
            return inputRequest;
        }
        private void SetExtraValue(DispatcherMessage dispatcherMessage, string extraValueData)
        {
            dispatcherMessage.SetExtraValue(ConstVariables.KeyNameSetExtra, extraValueData);
        }

    }
}

