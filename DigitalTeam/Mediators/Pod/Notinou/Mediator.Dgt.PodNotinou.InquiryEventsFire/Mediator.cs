using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Dgt.PodNotinou.InquiryEventsFire.Shared;
using Mediator.Dgt.PodNotinou.InquiryEventsFire.Helpers;
using System.Web;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire;

public class Mediator : IMediator
{
    /// <summary>
    /// ESBDGT-769
    /// دریافت وضعیت رخداد رویداد
    /// </summary>
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var headers = new Dictionary<string, string>
            {
                { "apiToken", dispatcherMessage.ApiOptions[ConstVariables.NotinouToken] }
            };

            HeaderHelpers.AddHeaders(dispatcherMessage, headers);

            dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri)
                .Replace("{RequestId}", inputRequest.RequestId);

            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                throw new MediatorException("PodNotinouResponseIsNull", (int)RsCodeTypes.UnknownError);

            var message = (!response.HasError.GetValueOrDefault(true)) ?
                await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                : await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode.ToSafeString());

            var duplicateCodes = dispatcherMessage.StaticValues[ConstVariables.InquiryEventsFireDuplicateCodes].ToSafeString().SplitString(",").ToList();
            if (duplicateCodes.Any(response.ErrorCode.ToSafeString().Contains))
                message.FaMessage = response.ErrorDescription;

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrEmpty(response.ErrorDescription))
                message.FaMessage = response.ErrorDescription;

            dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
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
