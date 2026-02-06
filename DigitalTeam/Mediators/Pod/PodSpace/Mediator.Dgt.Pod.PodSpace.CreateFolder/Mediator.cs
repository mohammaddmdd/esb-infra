using Mediator.Dgt.Pod.PodSpace.CreateFolder.Helpers;
using Mediator.Dgt.Pod.PodSpace.CreateFolder.Models;
using Mediator.Dgt.Pod.PodSpace.CreateFolder.Shared;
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

namespace Mediator.Dgt.Pod.PodSpace.CreateFolder;

/// <summary>
/// ESBDGT-784
///  ایجاد فولدر ایجاد پوشه 
/// /// </summary>
public class Mediator : IMediator
{
    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {
            var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();


            var headers = new Dictionary<string, string>
            {
                { ConstVariables.Authorization, $"Bearer {(string.IsNullOrWhiteSpace(inputRequest.Token)?dispatcherMessage.ApiOptions[Settings.PodSpaceToken]:inputRequest.Token) }" }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headers);

            dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);

            dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlencoded;

            dispatcherMessage.HttpMethod = HttpMethodType.Post;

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
                throw new MediatorException("CreateFolderResponseIsNull", (int)RsCodeTypes.UnknownError);

            Message message = dispatcherMessage.IsSuccessStatusCode ?
                await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult) :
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
            logger.MediatorOutFlowCatch(ex.Message, ex);
            throw new MediatorException(ex.Message, (int)RsCodeTypes.UnknownError);
        }
    }
}
