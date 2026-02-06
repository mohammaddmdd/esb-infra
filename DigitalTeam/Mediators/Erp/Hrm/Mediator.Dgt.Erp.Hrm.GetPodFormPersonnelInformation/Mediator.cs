using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Models;
using Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation.Shared;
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

namespace Mediator.Dgt.Erp.Hrm.GetPodFormPersonnelInformation
{
    /// <summary>
    /// ESBDGT-938
    /// سرویس اطلاعات پرسنلی کاربران erp
    /// Successful Conditions : response.Success = true
    /// </summary>
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var token = dispatcherMessage.GetExtraValue<string>(dispatcherMessage.StaticValues.GetValue("ErpTokenName"));
                AddTokenToHeader(dispatcherMessage, token);

                dispatcherMessage.SecondaryBodyBytes = OutputRequest.Create(inputRequest).ToSafeJson().ConvertToBytes();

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
                    throw new MediatorException(ConstVariables.NullResponseMediatorExceptionMsg, (int)RsCodeTypes.UnknownError);

                Message message = null;
                var isSuccess = false;
                if (dispatcherMessage.IsSuccessStatusCode && response.Success.GetValueOrDefault(false))
                {
                    if ((response.Data?.Any()).GetValueOrDefault(false))
                    { 
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.SuccessResult);
                        isSuccess = true;
                    }
                    else
                    {
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeTypes.RecordNotFoundGeneral);
                        isSuccess = true;
                    }

                }
                else
                {
                    message = await requestManager.GetThirdPartyResultMessages(ConstVariables.ErpSource, ((int)dispatcherMessage.StatusCode).ToSafeString());
                }


                var duplicateCodes = dispatcherMessage.StaticValues[Settings.DuplicateCode].ToSafeString().Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();

                if (duplicateCodes.Contains(((int)dispatcherMessage.StatusCode).ToSafeString()))
                    message.FaMessage = response.Message.ToSafeString();

                if (message.RsCode == (int)RsCodeTypes.UnknownError && !string.IsNullOrWhiteSpace(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Create(message, response, isSuccess).ToSafeJson();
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

        private void AddTokenToHeader(IDispatcherMessage dispatcherMessage, string token)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Authorization"))
            {
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { token });
            }
            else
            {
                dispatcherMessage.RequestHeaders["Authorization"] = new[] { token };
            }
        }
    }
}
