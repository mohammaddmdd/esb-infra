using Mediator.Dgt.Pod.PodSpace.ShareEntity.Helpers;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Models;
using Mediator.Dgt.Pod.PodSpace.ShareEntity.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Web;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity;

/// <summary>
/// ESBDGT-832
/// اشتراک گذاری خصوصی فایل یا پوشه
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

            var token = string.IsNullOrWhiteSpace(inputRequest.Token) ? dispatcherMessage.ApiOptions[Settings.PodSpaceToken].ToSafeString() : inputRequest.Token;
            var headers = new Dictionary<string, string>
            {
                { ConstVariables.Authorization,$"Bearer {token}" },
                { ConstVariables.Accept, ConstVariables.ContentTypeApplicationJson }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);

            DateTime dateTime = (DateTime)inputRequest.Expiration.ToDateTime(nameof(inputRequest.Expiration), logger);

            long timeStamp = dateTime.ConvertDateTimeToTimeStamp(ConstVariables.InputDateTimeFormat, logger);


            dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri)
                .Replace("{hash}", inputRequest.Hash).Replace("{identity}", inputRequest.Identity);

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest, timeStamp);

            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;

        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorInFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

            if (response == null)
                throw new MediatorException("ShareEntityResponseIsNull", (int)RsCodeTypes.UnknownError);

            Message message = dispatcherMessage.IsSuccessStatusCode ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
                await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodSpaceSource, response.Status.ToSafeString());

            var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            if (duplicateCodes.Contains(response.Status.ToSafeString()))
                message.FaMessage = response.Message.ToSafeString();

            if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                message.FaMessage = response.Message;

            dispatcherMessage.EndPointResponse = Result.Create(message, response, logger).ToSafeJson();
            dispatcherMessage.ContentType = ConstVariables.ContentTypeApplicationJson;
        }
        catch (MediatorException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.MediatorOutFlowCatch($"Unhandled - {ex.Message}", ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }
    private static string GetToken(DispatcherMessage dispatcherMessage, string token)
    {
        if (!string.IsNullOrEmpty(token))
            return token;

        return dispatcherMessage.ApiOptions[Settings.PodSpaceToken];

    }
}
