using Google.Protobuf.WellKnownTypes;
using Mediator.Dgt.Pod.Medad.DocumentPreview.Helpers;
using Mediator.Dgt.Pod.Medad.DocumentPreview.Models;
using Mediator.Dgt.Pod.Medad.DocumentPreview.Models.ResponseModels;
using Mediator.Dgt.Pod.Medad.DocumentPreview.Shared;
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

namespace Mediator.Dgt.Pod.Medad.DocumentPreview
{
    /// <summary>
    /// ESBDGT-844
    /// سرویس دریافت پیش نمایش سند
    /// Successful Conditions : dispatcherMessage.StatusCode
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.MedadToken]}"},
                    { ConstVariables.AcceptLanguage , dispatcherMessage.ApiOptions[Settings.AcceptLanguage]},

                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);

                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri)
                .Replace("{slug}", inputRequest.Slug.ToSafeString());

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(dispatcherMessage.ApiOptions[Settings.ResponseType]);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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

               
                Message message;
                Response response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("DocumentPreviewResponseIsNull", (int)RsCodeTypes.UnknownError);

                if (dispatcherMessage.IsSuccessStatusCode)
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodMedadSource, ((int)dispatcherMessage.StatusCode).ToSafeString());

                    List<string> medadMessages = response.Error?.Where(x => !string.IsNullOrWhiteSpace(x.Message)).Select(x => x.Message).ToList();
                    if (!(medadMessages?.Any()).GetValueOrDefault(false))
                    {
                        logger.LogInformation("Error Messages was Empty or Null");
                        medadMessages.Add(response.Message);
                    }

                    message.FaMessage = medadMessages.CreateErrorMessage();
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
}
