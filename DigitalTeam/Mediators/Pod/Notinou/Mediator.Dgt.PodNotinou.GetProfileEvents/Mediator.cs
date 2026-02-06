using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Models;
using Mediator.Dgt.PodNotinou.GetProfileEvents.Shared;
using HeaderHelper = Mediator.Dgt.PodNotinou.GetProfileEvents.Helpers.HeaderHelper;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.PodNotinou.GetProfileEvents
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.MaxSizeValidate(dispatcherMessage.ApiOptions["Dgt-PodNotinouGetProfileEvents-MaxSize"].ToSafeLong());
                var requestHeaders = new Dictionary<string, string>
                {
                    { "apiToken", dispatcherMessage.ApiOptions["NotinouToken"] },
                };
                HeaderHelper.AddOrUpdateRange(requestHeaders, dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.ContentType = ConstVariables.ContentTypePlainText;
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                    throw new MediatorException("PodNotinouGetProfileEventsResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = null;
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if (response.Content == null || !response.Content.Any())
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages("PodNotinouGetProfileEvents", response.ErrorCode);
                }
                var duplicateCodes = dispatcherMessage.StaticValues["GetProfileEventsDuplicateCodes"].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, logger, (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound)).ToSafeJson();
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
