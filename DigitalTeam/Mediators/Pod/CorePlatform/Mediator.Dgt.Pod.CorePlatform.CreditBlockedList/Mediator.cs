using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Helpers;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models;
using Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList
{
    /// <summary>
    /// ESBDGT-981
    /// دریافت لیست مسدودی ها
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.Size.IsExceded(dispatcherMessage.ApiOptions[Settings.MaxSize].ToSafeLong()))
                {
                    var errorList = new List<ErrorItem>() { new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.Size), ParamPath = nameof(inputRequest.Size), Values = null } };

                    throw new MediatorException(ConstVariables.InvalidSizeError, (int)RsCodeTypes.InvalidValue, errorList);
                }

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.PodToken] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                    throw new MediatorException(ConstVariables.MediatorExceptionMessage, (int)RsCodeTypes.UnknownError);

                Message message = null;
                if (!response.HasError.GetValueOrDefault(true))
                {
                    if ((response.CreditsBlocked?.Any()).GetValueOrDefault(false))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());


                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                var isSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult || message.RsCode == (int)RsCodeTypes.RecordNotFoundGeneral;

                dispatcherMessage.EndPointResponse = Result.Create(message, isSuccess, response, logger).ToSafeJson();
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
