using Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Helpers;
using Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Models;
using Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Dgt.Pod.CorePlatform.ValidateDepositPodSign
{
    /// <summary>
    /// ESBDGT-863 - ESBDGT-918
    /// سرویس اعتبار سنجی امضا حساب سپرده دیجیتال
    /// </summary>
    /// Successful Conditions : response.HasError = false
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (!CommonHelper.IsValidCustomerNumber(inputRequest.CustomerNumber))
                {
                    var errorList = new List<ErrorItem>() {
                        new ErrorItemWithValue { Code = (int)RsCodeTypes.WrongInputParameters, ParamName = nameof(inputRequest.CustomerNumber), ParamPath = nameof(inputRequest.CustomerNumber), Values = null }
                    };

                    throw new MediatorException(ConstVariables.InvalidCustomerNumberError, (int)RsCodeTypes.WrongInputParameters, errorList);
                }

                var requestHeaders = new Dictionary<string, string>
                {
                    { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.Token] },
                    { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeadersHelper.AddHeaders(dispatcherMessage, requestHeaders);

                dispatcherMessage.UrlEncodeParams = OutputRequest.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = ConstVariables.ContentTypeUrlEncoded;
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

                var message = !response.HasError.GetValueOrDefault(true)
                                ? await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult)
                                : await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());

                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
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
    }
}
