using Mediator.Dgt.PodNotinou.EventActivation.Helpers;
using Mediator.Dgt.PodNotinou.EventActivation.Models;
using Mediator.Dgt.PodNotinou.EventActivation.Shared;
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

namespace Mediator.Dgt.PodNotinou.EventActivation
{
    /// <summary>
    /// ESBDGT-624
    /// فعال یا غیر فعال کردن یک رویداد برای پروفایل کاربر
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.KeyNotinouToken, dispatcherMessage.ApiOptions[ConstVariables.ValueNotinouToken] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.HttpMethod = HttpMethodType.Patch;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest, logger).ToJson().ConvertToBytes();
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
                    throw new MediatorException("PodNotinouResponseIsNull", 0);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                    await requestManager.GetResultMessageByRsCode(1) :
                    await requestManager.GetThirdPartyResultMessages("PodNotinou", response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.PodNotinouDuplicateCodes].ToSafeString().SplitString(",").ToList();
                if (duplicateCodes.Any(response.ErrorCode.ToSafeString().Contains))
                    message.FaMessage = response.ErrorDescription;

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToSafeJson();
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
