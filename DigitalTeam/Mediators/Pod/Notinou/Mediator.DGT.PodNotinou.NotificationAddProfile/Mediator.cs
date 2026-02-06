using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Models;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Shared;
using System.Linq;
using Mediator.DGT.PodNotinou.NotificationAddProfile.Helper;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest, logger).ToJson();

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.KeyNotinouToken, dispatcherMessage.ApiOptions[ConstVariables.ValueNotinouToken] },
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("PodNotinouResponseIsNull", (int)RsCodeType.OperationFailedProblem);

                var message = (!response.HasError.GetValueOrDefault(true)) ?
                    await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult)
                    : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode);

                var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.KeyPodNotinouDuplicateCodes].ToSafeString().SplitString(",").ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == 0 && !string.IsNullOrEmpty(response.ErrorDescription))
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
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }
    }
}
