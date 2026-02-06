using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Helpers;
using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models;
using Mediator.Dgt.PodNotinou.InquiryActionTemplates.Shared;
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
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mediator.Dgt.PodNotinou.InquiryActionTemplates
{
    /// <summary>
    /// ESBDGT-591
    /// سرویس دریافت لیست قالب های اضافی برای کاربر
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.Size.IsExceded(dispatcherMessage.ApiOptions[Settings.MaxSize].ToSafeInt()))
                    throw new MediatorException(ConstVariables.InvalidSizeError, (int)RsCodeTypes.WrongInputParameters, ExceptionHelper.GenerateErrors((int)RsCodeTypes.InvalidValue, ConstVariables.Size, ConstVariables.Size, null));

                var requestHeader = new Dictionary<string, string>
                {
                    { ConstVariables.ApiToken, dispatcherMessage.ApiOptions[Settings.NotinouToken] }
                };
                HeadersHelper.AddHeaders(dispatcherMessage, requestHeader);

                dispatcherMessage.EndPointModel.EndPointUri = HttpUtility.UrlDecode(dispatcherMessage.EndPointModel.EndPointUri)
                    .Replace("{eventId}", inputRequest.EventId.ToSafeString()).Replace("{actionId}", inputRequest.ActionId.ToSafeString());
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
                    throw new MediatorException("InquiryActionTemplatesResponseIsNull", (int)RsCodeTypes.UnknownError);

                Message message = new();

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    if ((response.Content?.Any()).GetValueOrDefault(false))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFound);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.PodNotinouSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.ErrorDescription.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.ErrorDescription))
                    message.FaMessage = response.ErrorDescription;

                var isSuccess = (message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFound);
                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess, logger).ToSafeJson();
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
