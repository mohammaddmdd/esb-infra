using Mediator.Ex.Pod.AddUser.Helpers;
using Mediator.Ex.Pod.AddUser.Models;
using Mediator.Ex.Pod.AddUser.Shared;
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

namespace Mediator.Ex.Pod.AddUser
{
    /// <summary>
    /// ESBDGT-260, ESBDGT-480
    /// تعریف کاربر جدید
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>()
                    : impureInputRequest.JsonDeserialize<InputRequest>();

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token, dispatcherMessage.ApiOptions[Settings.Token] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] },
                    { ConstVariables.Authorization , $"Basic {Convert.ToBase64String($"{dispatcherMessage.ApiOptions["EsbPodClientId"]}:{dispatcherMessage.ApiOptions["EsbPodClientSecret"]}".ConvertToBytes())}"},
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions[Settings.AcceptLanguage]}
                };
                HeaderHelpers.AddHeaders(requestHeaders, dispatcherMessage);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateOutFlow");

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodUsersResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                var message = (dispatcherMessage.IsSuccessStatusCode)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues.GetValueOrDefault(Settings.DuplicateCodes, string.Empty).ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                var ssoId = string.Empty;
                if (dispatcherMessage.ResponseHeaders.TryGetValue("Location", out var headerSsoId))
                    ssoId = headerSsoId.FirstOrDefault().Split('/').Last();

                dispatcherMessage.EndPointResponse = Result.Create(message, response, ssoId).ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
                logger.LogInformation($"AddUserEsbResultIsCreatedWithSsoId {ssoId}");

                dispatcherMessage.FlowState = false;
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}