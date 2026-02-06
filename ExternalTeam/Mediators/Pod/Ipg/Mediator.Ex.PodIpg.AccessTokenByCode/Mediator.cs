using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Collections.Generic;
using Mediator.Ex.PodIpg.AccessTokenByCode.Models;
using HeaderHelper = Mediator.Ex.PodIpg.AccessTokenByCode.Helpers.HeaderHelper;

namespace Mediator.Ex.PodIpg.AccessTokenByCode
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                dispatcherMessage.UrlEncodeParams = OutputRequest.Set(inputRequest,
                    dispatcherMessage.StaticValues["PodIpgProductId"],
                    dispatcherMessage.StaticValues["PodIpgGrantType"],
                    dispatcherMessage.ApiOptions["PodIpgClientId"],
                    dispatcherMessage.ApiOptions["PodIPgClientSecret"],
                    dispatcherMessage.StaticValues["AccessTokenByCode_ScApiKey"]);

                var requestHeaders = new Dictionary<string, string>
                {
                    { "_token_", dispatcherMessage.ApiOptions["PodIpgToken"] },
                    { "_token_issuer_", dispatcherMessage.StaticValues["PodIpgTokenIssuer"] }
                };

                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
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
                    throw new MediatorException("PodIpgResponseIsNull", 0);

                var responseToken = !string.IsNullOrWhiteSpace(response?.Result?.Result) ? response.Result.Result.JsonDeserialize<ResponseTokenData>() : null;

                var message = response.Result?.StatusCode == 200 ?
                                await requestManager.GetResultMessageByRsCode(1) :
                                responseToken != null ?
                                    await requestManager.GetThirdPartyResultMessages("PodIpg", responseToken.Error) :
                                    await requestManager.GetResultMessageByRsCode(0);

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response?.Message;

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(responseToken?.ErrorDescription))
                    message.FaMessage = responseToken?.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Set(message, response, responseToken).ToJson();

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

