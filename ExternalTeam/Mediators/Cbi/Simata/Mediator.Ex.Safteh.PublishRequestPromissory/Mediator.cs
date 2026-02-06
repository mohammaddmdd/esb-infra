using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.Safteh.PublishRequestPromissory.Models;
using HeaderHelper = Mediator.Ex.Safteh.PublishRequestPromissory.Helpers.HeadersHelper;

namespace Mediator.Ex.Safteh.PublishRequestPromissory
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var saftehToken = dispatcherMessage.GetExtraValue<string>("SaftehToken");

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";

                var headersKeyValues = new Dictionary<string, string>
                {
                    { "terminalId", dispatcherMessage.ApiOptions["SaftehTerminalId"] },
                    { "token", saftehToken },
                    { "clientInfo", inputRequest.ClientInfo },
                };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, headersKeyValues);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("SimataResponseIsNull", 0);

                var message = response.ResCode == 1
                     ? await requestManager.GetResultMessageByRsCode(1)
                     : await requestManager.GetThirdPartyResultMessages("Simata", response?.ResCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ResMessage))
                    message.FaMessage = response?.ResMessage;

                var result = Result.Set(message, response);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}