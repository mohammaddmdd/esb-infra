using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Afra.GetLastConscriptStatusV3.Helpers;
using Mediator.Afra.GetLastConscriptStatusV3.Models;
using Mediator.Afra.GetLastConscriptStatusV3.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;

//ESBEX-3778
namespace Mediator.Afra.GetLastConscriptStatusV3
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                if (inputRequest.BirthDate is null || string.IsNullOrWhiteSpace(inputRequest.BirthDate))
                {
                    var birthDate = dispatcherMessage.GetExtraValue<string>($"{MediatorConst.Request}-{dispatcherMessage.GetMediatorName().ToUpper()}");

                    if (birthDate is null || string.IsNullOrWhiteSpace(birthDate))
                    {
                        logger.LogInformation("BirthDate Is null");
                        dispatcherMessage.EndPointResponse = Result.Create(await requestManager.GetResultMessageByRsCode((int)RsCodeType.WrongInputParameters)).ToSafeJson();
                    }
                    inputRequest.BirthDate = birthDate;
                }

                inputRequest.Validate();

                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Username);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.Password);
                var outputRequest = OutputRequest.Create(inputRequest, username, password);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;

                var bundleId = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.BundleIdValue);
                var userKey = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UserKeyValue);

                CalculateHeader(dispatcherMessage, bundleId, userKey);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("EndPointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var traceId = string.Empty;

                if (dispatcherMessage.ResponseHeaders.TryGetValue(MediatorConst.TraceId, out var headerTraceId))
                    traceId = headerTraceId.FirstOrDefault();

                Message message;
                Result result;

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = JsonConvert.DeserializeObject<Response>(dispatcherMessage.EndPointResponse);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, traceId, response);
                }
                else
                {
                    var response = JsonConvert.DeserializeObject<FailedResponse>(dispatcherMessage.EndPointResponse);
                    message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, response.Code?.ToSafeString());
                    if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(response.Message))
                        message.FaMessage = response.Message;
                    result = Result.Create(message, traceId);

                }

                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region Private Methods

        public static void CalculateHeader(DispatcherMessage dispatcherMessage, string bundleId, string userKey)
        {
            var headerKeyValue = new Dictionary<string, string>()
            {
                { MediatorConst.BundleId, bundleId},
                { MediatorConst.UserKey, userKey},
                { MediatorConst.ContentType,MediatorConst.JsonContentType}
            };
            HeadersHelper.AddHeaders(dispatcherMessage, headerKeyValue);
        }

        #endregion
    }
}
