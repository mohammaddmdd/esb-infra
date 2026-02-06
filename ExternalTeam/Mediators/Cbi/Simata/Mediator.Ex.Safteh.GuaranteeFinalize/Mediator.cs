using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Safteh.GuaranteeFinalize.Models;
using Mediator.Ex.Safteh.GuaranteeFinalize.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Safteh.GuaranteeFinalize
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
                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();                
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

                var headersKeyValues = new Dictionary<string, string>
                {
                    { "terminalId", dispatcherMessage.ApiOptions["SaftehTerminalId"] },
                    { "token", saftehToken },
                    { "clientInfo", inputRequest.ClientInfo },
                };

                HeadersHelper.AddHeaders(dispatcherMessage,headersKeyValues);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message,0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsNull", 4129);

                var response = dispatcherMessage.EndPointResponse.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", 4129);

                var message = response.ResCode == 1
                     ? await requestManager.GetResultMessageByRsCode(1)                     
                     : await requestManager.GetThirdPartyResultMessages("Simata", response?.ResCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ResMessage))
                    message.FaMessage = response?.ResMessage;

                dispatcherMessage.EndPointResponse = Result.Set(message, message.RsCode == 1 ? response : null).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message,ex);
                throw new MediatorException(ex.Message,0);
            }
        }
    }
}
