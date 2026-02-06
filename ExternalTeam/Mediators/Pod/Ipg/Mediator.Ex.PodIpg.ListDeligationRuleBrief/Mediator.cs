using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeaderHelper = Mediator.Ex.PodIpg.ListDeligationRuleBrief.Helpers.HeaderHelper;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.ValidateRequest();

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_",dispatcherMessage.ApiOptions["PodIpgToken"] },
                    { "_token_issuer_", dispatcherMessage.StaticValues["PodIpgTokenIssuer"] }
                };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "text/plain";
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
                    throw new MediatorException("ResponseNull", 0);

                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode(1)
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response?.ErrorCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Set(message, response).ToJson();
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
