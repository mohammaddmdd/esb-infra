using Mediator.Ex.Safteh.DeleteRequest.Models;
using Mediator.Ex.Safteh.DeleteRequest.Shared;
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
using System.Threading.Tasks;
using Mediator.Ex.Safteh.DeleteRequest.Helpers;

namespace Mediator.Ex.Safteh.DeleteRequest
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var body = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}");
                if (string.IsNullOrEmpty(body))
                    body = dispatcherMessage.BodyBytes.ConvertToString();

                var saftehToken = dispatcherMessage.GetExtraValue<string>("SaftehToken");
                var inputRequest = body.JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest).ToSafeJson();

                var headersKeyValues = new Dictionary<string, string>
                {
                    { "terminalId", dispatcherMessage.ApiOptions["SaftehTerminalId"] },
                    { "token", saftehToken }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", (int)RsCodeType.UnknownError);

                var message = response.ResCode == (int)RsCodeType.SuccessResult
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages("Simata", response?.ResCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ResMessage))
                    message.FaMessage = response?.ResMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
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
