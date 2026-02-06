using Mediator.Dgt.Pod.Medad.UploadFile.Helpers;
using Mediator.Dgt.Pod.Medad.UploadFile.Models;
using Mediator.Dgt.Pod.Medad.UploadFile.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Text;
using MultipartContent = ServiceBus.ApiGateway.Core.Business.MessageQueue.MultipartContent;

namespace Mediator.Dgt.Pod.Medad.UploadFile;

/// <summary>
/// ESBDGT-816
///  سرویس آپلود فایل فرم قرارداد کاغذی
/// </summary>
public class Mediator : IMediator
{

    public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
    {
        try
        {

            var header = new Dictionary<string, string>
            {
                { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.MedadToken]}"}
            };

            HeadersHelper.AddHeaders(dispatcherMessage, header);

            Dictionary<string, MultipartContent> multipartContent = dispatcherMessage.MultipartContents;

            if (multipartContent != null &&
                multipartContent.TryGetValue("output", out MultipartContent? content) &&
                content?.Content != null)
            {
                string output = Encoding.UTF8.GetString(multipartContent["output"].Content);
                dispatcherMessage.EndPointModel.EndPointUri = dispatcherMessage.EndPointModel.EndPointUri + $"?output={output}";
            }

            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = ConstVariables.MultipartFormData;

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
            Message message = null;
            Response response = null;
            string file = string.Empty;

            response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
            if (response == null)
                throw new MediatorException("MedadUploadFileResponseIsNull", (int)RsCodeTypes.UnknownError);

            if (dispatcherMessage.IsSuccessStatusCode)
                message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
            else
            {
                message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodMedadSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                var medadMessages = response.Message?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
                if ((medadMessages?.Any()).GetValueOrDefault(false))
                    message.FaMessage = medadMessages.CreateErrorMessage();
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.NoMessageReceived);
            }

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
}