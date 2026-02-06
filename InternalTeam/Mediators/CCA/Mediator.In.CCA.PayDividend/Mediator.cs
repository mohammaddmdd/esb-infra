using Mediator.In.CCA.PayDividend.Helpers;
using Mediator.In.CCA.PayDividend.Models;
using Mediator.In.CCA.PayDividend.Shared;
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

namespace Mediator.In.CCA.PayDividend
{
    /// <summary>
    /// پرداخت سود سهام
    /// ESBDGT-532
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var HttpMethodString = HttpMethodType.Post.ToString().ToUpper();
                var pathAndQuery = new Uri(dispatcherMessage.GetEndPoint()).PathAndQuery;
                var apiKey = dispatcherMessage.ApiOptions[Settings.ApiKey];
                var outputJson = OutputRequest.Create(inputRequest, logger).ToSafeJson();

                var data = $"{HttpMethodString}#{pathAndQuery}#{apiKey}#{outputJson}";
                var signedData = data.SignSHA1(dispatcherMessage.ApiOptions[Settings.PrivateKey], logger);

                var headers = new Dictionary<string, string>
                {
                    { ConstVariables.ApiKey, dispatcherMessage.ApiOptions[Settings.ApiKey] },
                    { ConstVariables.Signature, signedData }
                };
                HeaderHelpers.AddHeaders(dispatcherMessage, headers);

                dispatcherMessage.SecondaryBodyBytes = outputJson.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PayDividendResponseIsNull", (int)RsCodeTypes.UnknownError);

                var message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CCASourceName, response.RsCode.ToSafeString());
                if (message.RsCode != (int)RsCodeTypes.SuccessResult)
                    message.FaMessage = !string.IsNullOrEmpty(response?.Message) ? response?.Message : message.FaMessage;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
                dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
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