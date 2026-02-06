using Mediator.Dgt.Pod.SSO.AddThings.Helpers;
using Mediator.Dgt.Pod.SSO.AddThings.Models;
using Mediator.Dgt.Pod.SSO.AddThings.Shared;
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

namespace Mediator.Dgt.Pod.SSO.AddThings
{
    /// <summary>
    /// ESBDGT-477, ESBDGT-480
    /// تعریف اشیا
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                logger.LogInformation($"StepIndex {dispatcherMessage.MediatorIndex} - MediateInFlow");

                var impureInputRequest = dispatcherMessage.GetExtraValue<string>($"{ConstVariables.PrefixRequest}-{dispatcherMessage.GetMediatorName()}");
                var inputRequest = string.IsNullOrWhiteSpace(impureInputRequest) ?
                    dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>() : impureInputRequest.JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.Token]}"},
                    { ConstVariables.AcceptLanguage, dispatcherMessage.ApiOptions[Settings.AcceptLanguage]}
                };

                HeaderHelpers.AddHeaders(header, dispatcherMessage);
                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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
                    throw new MediatorException("AddThingsResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = dispatcherMessage.IsSuccessStatusCode
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodSsoSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    response = null;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
                dispatcherMessage.SetExtraValue($"{ConstVariables.PrefixResponse}-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse.ToSafeString());
                logger.LogInformation($"AddThingsEsbResultIsCreated-FlowChangedTo: {ConstVariables.AddThingsResultMediator}");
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
    }
}