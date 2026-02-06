using Mediator.Ex.Pod.UsersIdentity.Helpers;
using Mediator.Ex.Pod.UsersIdentity.Models;
using Mediator.Ex.Pod.UsersIdentity.Shared;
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

namespace Mediator.Ex.Pod.UsersIdentity
{
    /// <summary>
    /// ESBDGT-261, ESBDGT-480
    /// دریافت اطلاعات کاربر بدون توکن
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

                dispatcherMessage.EndPointModel.EndPointUri = $"{dispatcherMessage.GetEndPoint()}/{inputRequest.IdentityValue}";
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Set(inputRequest);

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization ,$"Basic {Convert.ToBase64String($"{dispatcherMessage.ApiOptions["EsbPodClientId"]}:{dispatcherMessage.ApiOptions["EsbPodClientSecret"]}".ConvertToBytes())}"},
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions.GetValueOrDefault(Settings.AcceptLanguage, string.Empty).ToSafeString()}
                };
                HeaderHelpers.AddHeaders(requestHeaders, dispatcherMessage);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
            }
            catch (MediatorException ex)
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
                    throw new MediatorException("PodUsersIdentityResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues.GetValueOrDefault(Settings.DuplicateCodes, string.Empty).ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Set(message, message.RsCode == (int)RsCodeTypes.SuccessResult ? response : null).ToSafeJson();
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse.ToSafeString());
                dispatcherMessage.SetExtraValue($"{ConstVariables.UsersIdentitySsoId}", response?.Sub);
                dispatcherMessage.ContentType = "application/json";

                logger.LogInformation($"UsersIdentityEsbResultIsCreated-FlowChangedTo: {ConstVariables.UsersIdentityResultMediator}");
            }
            catch (MediatorException me)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
            }
        }
    }
}