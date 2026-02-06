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
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Shared;
using HeaderHelper = Mediator.Ex.PodIpg.GetBusinessCallBackUris.Helpers.HeaderHelper;
using Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.OutputResponseModels;
using System.Linq;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate(dispatcherMessage.StaticValues[ConstVariables.KeyMaxSize].ToSafeLong(), dispatcherMessage.StaticValues[ConstVariables.KeyHasCheckOnMaxSize].ToSafeBool());

                var requestHeaders = new Dictionary<string, string>
                {
                    {ConstVariables.KeyTokenIssuer, dispatcherMessage.StaticValues[ConstVariables.ValueTokenIssuer].ToSafeString() },
                    { ConstVariables.KeyToken, dispatcherMessage.ApiOptions[ConstVariables.ValueToken]}

                };
                HeaderHelper.AddOrUpdateRange(dispatcherMessage, requestHeaders);

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = ConstVariables.ContetType;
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
                    throw new MediatorException("PodIpgResponseIsNull", (int)RsCodeType.UnknownError);

                var message = !response.HasError.GetValueOrDefault(true)
                    ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages("PodIpg", response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.DuplicateCodes].ToSafeString().SplitString(",").ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeType.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response).ToJson();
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
