using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Ex.PodIpg.ApplyVoucher.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using HeaderHelper = Mediator.Ex.PodIpg.ApplyVoucher.Helpers.HeaderHelper;
using Mediator.Ex.PodIpg.ApplyVoucher.Shared;
using System.Linq;

namespace Mediator.Ex.PodIpg.ApplyVoucher
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.ValidateRequest();
                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken] },
                    { ConstVariables.KeyTokenIssuer, dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer] },
                    //.ToSafeString() Inorder to if GetExtraValue returns null in any case ,then the mediator will never invoke un expected exception
                    { ConstVariables.KeyOtt, dispatcherMessage.GetExtraValue<string>(ConstVariables.ValueOtt).ToSafeString() },
                };
                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.ContentType = "text/plain";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.CreateRequest(inputRequest);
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
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response?.ErrorCode);

                List<string> duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.DuplicateCodes].ToSafeString().SplitString(",").ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response?.Message;

                dispatcherMessage.EndPointResponse = Result.Set(message, response, logger).ToJson();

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
