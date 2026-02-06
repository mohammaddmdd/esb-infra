using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Helpers;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.OutputRequstModels;
using Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Shared;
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

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest, logger).ToJson();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.KeyNotinouToken, dispatcherMessage.ApiOptions[ConstVariables.ValueNotinouToken] },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Put;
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

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.KeyPodNotinouDuplicateCodes].ToSafeString().SplitString(",").ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == 0 && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;


                dispatcherMessage.EndPointResponse = Result.Create(message).ToSafeJson();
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
