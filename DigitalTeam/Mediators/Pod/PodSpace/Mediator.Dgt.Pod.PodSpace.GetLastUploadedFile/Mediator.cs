using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Helpers;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models;
using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Shared;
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
using System.Net;
using System.Web;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile;

/// <summary>
/// ESBDGT-723
///  دریافت آخرین فایل آپلود شده 
/// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


            var headers = new Dictionary<string, string>
            {
                { ConstVariables.Authorization,$"Bearer {GetToken(dispatcherMessage,inputRequest.Token)}" },
                { ConstVariables.Accept, ConstVariables.ContentTypeApplicationJson }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);
            dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);

            dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri)
                .Replace("{HASH}", inputRequest.Hash);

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
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }

    public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
            if (response == null)
                throw new MediatorException("GetLastUploadedFileResponseIsNull", (int)RsCodeTypes.UnknownError);

            Message message = new Message();

            if (dispatcherMessage.IsSuccessStatusCode)
            {
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
            }
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.DgtPodSpaceSource, response.Status.ToSafeString());
            }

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
            logger.MediatorOutFlowCatch(ex.Message, ex);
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
