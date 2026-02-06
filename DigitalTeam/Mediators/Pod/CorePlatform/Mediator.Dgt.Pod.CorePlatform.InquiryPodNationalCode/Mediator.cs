using Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Helpers;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Models;
using Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode.Shared;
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

namespace Mediator.Dgt.Pod.CorePlatform.InquiryPodNationalCode
{
    /// <summary>
    /// ESBDGT-958
    /// استعلام کدملی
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
                      { ConstVariables.Token , dispatcherMessage.ApiOptions[Settings.PodToken] },
                      { ConstVariables.TokenIssuer, dispatcherMessage.ApiOptions[Settings.TokenIssuer] }
                };

                HeaderHelpers.AddHeaders(dispatcherMessage, headers);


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
                    throw new MediatorException("InquiryPodNationalCodeISNull", (int)RsCodeTypes.UnknownError);

                Message message = new Message();
                var isSuccess = false;

                if (!response.HasError.GetValueOrDefault(true)) 
                {
                    if ((response.Result?.Any()).GetValueOrDefault(false))
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);

                    else
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);

                    isSuccess = true;
                }
                else
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.CorePlatformSource, response.ErrorCode.ToSafeString());


                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCodes].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
                if (duplicateCodes.Contains(response.ErrorCode.ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;



                var ResultModelOutFlow = Result.Create(message, response, isSuccess, logger).ToSafeJson();
                dispatcherMessage.EndPointResponse = ResultModelOutFlow;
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
