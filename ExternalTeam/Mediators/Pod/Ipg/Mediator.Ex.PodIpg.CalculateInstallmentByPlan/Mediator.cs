using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models;
using HeaderHelper = Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers.HeaderHelper;
using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Shared;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var requestHeaders = new Dictionary<string, string>
                {
                    {ConstValues.TokenIssuer, dispatcherMessage.StaticValues[ConstValues.TokenIssuerKeyName].ToSafeString() },
                    { ConstValues.Token, dispatcherMessage.ApiOptions[ConstValues.TokenKeyName]}

                };
                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstValues.ContetType;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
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
                Response response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodIpgResponseIsNull", 0);
                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode(1)
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response.ErrorCode.ToSafeString());

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message,response).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
