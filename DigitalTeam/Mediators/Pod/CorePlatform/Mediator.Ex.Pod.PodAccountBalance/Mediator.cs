using Mediator.Ex.Pod.PodAccountBalance.Helper;
using Mediator.Ex.Pod.PodAccountBalance.Models;
using Mediator.Ex.Pod.PodAccountBalance.Shared;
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

namespace Mediator.Ex.Pod.PodAccountBalance
{
    /// <summary>
    /// ESBDGT-579
    /// استعلام موجودی حساب پاد
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var data = new Dictionary<string, string>
                {
                    { ConstVariables.TokenKey, dispatcherMessage.ApiOptions[ConstVariables.TokenValue] },
                    { ConstVariables.TokenIssuerKey, dispatcherMessage.StaticValues[ConstVariables.TokenIssuerValue] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, data);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariables.TextPlainContentType;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodResponseIsNull", (int)ResultCodeTypes.UnknownError);

                var message = (!response.HasError.GetValueOrDefault(true) && (response.Result == null)) ?
                    await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.TransactionNotFound) :
                    !response.HasError.GetValueOrDefault(true) ?
                    await requestManager.GetResultMessageByRsCode((int)ResultCodeTypes.Success) :
                    await requestManager.GetThirdPartyResultMessages(ConstVariables.PodIpgSource, response.ErrorCode.ToSafeString());

                bool isSuccess = (!response.HasError.GetValueOrDefault(true) && (response.Result == null)) ? 
                    (message.RsCode == (int)ResultCodeTypes.TransactionNotFound) : 
                    (message.RsCode == (int)ResultCodeTypes.Success);

                if (message.RsCode == (int)ResultCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)ResultCodeTypes.UnknownError);
            }
        }
    }
}