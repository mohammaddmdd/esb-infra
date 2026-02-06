using Mediator.Dgt.Pod.Medad.GetAllDocuments.Helpers;
using Mediator.Dgt.Pod.Medad.GetAllDocuments.Models;
using Mediator.Dgt.Pod.Medad.GetAllDocuments.Shared;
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

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments
{
    /// <summary>
    /// ESBDGT-842, ESBDGT-944
    ///  سرویس دریافت تمامی اسناد_مداد
    /// Successful Conditions : dispatcherMessage.StatusCode
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.Size > dispatcherMessage.ApiOptions[Settings.MaxSize].ToSafeInt())
                    throw new MediatorException(ConstVariables.RequiredParameterError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.PropertyGetAllDocument, ConstVariables.PropertyGetAllDocument, null));


                var header = new Dictionary<string, string>
                {
                    { ConstVariables.Authorization, $"Bearer {dispatcherMessage.ApiOptions[Settings.MedadToken]}"},
                    { ConstVariables.Accept_Language, dispatcherMessage.ApiOptions[Settings.Fa_Language]},
                };

                HeadersHelper.AddHeaders(dispatcherMessage, header);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("GetAllDocumentResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message;
                if (dispatcherMessage.IsSuccessStatusCode)

                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodMedadSource, ((int)dispatcherMessage.StatusCode).ToSafeString());
                    var medadMessages = response.Error?.Where(x => !string.IsNullOrWhiteSpace(x.Message)).Select(y => y.Message).ToList();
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
