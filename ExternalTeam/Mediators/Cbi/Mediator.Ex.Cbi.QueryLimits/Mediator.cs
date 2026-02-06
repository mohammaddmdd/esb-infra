using Mediator.Ex.Cbi.QueryLimits.Helpers;
using Mediator.Ex.Cbi.QueryLimits.Models;
using Mediator.Ex.Cbi.QueryLimits.Shared;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-4105- 4164
namespace Mediator.Ex.Cbi.QueryLimits
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                var username = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.UsernameValue);
                var password = CommonHelper.GetConfig(dispatcherMessage, MediatorConst.PasswordValue);
                CalculateHeader(dispatcherMessage, username, password);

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
                    throw new MediatorException("EndpointResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var response = JsonConvert.DeserializeObject<SuccessResponse>(dispatcherMessage.EndPointResponse);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.SetSuccess(message, response);
                }
                else
                {
                    var response = JsonConvert.DeserializeObject<FailedResponse>(dispatcherMessage.EndPointResponse);
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InvalidServerResponse);
                    result = Result.SetUnSuccess(message, response);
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

        #region PrivateMethod
        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string username, string password)
        {
            var auth = $"Basic {Convert.ToBase64String($"{username}:{password}".ConvertToBytes())}";
            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Accept,MediatorConst.AcceptValue },
                    { MediatorConst.ContentType , MediatorConst.JsonContentType},
                    { MediatorConst.Authorization, auth}
                };
            HeadersHelper.AddHeaders(dispatcherMessage, headers);
        }
        #endregion
    }
}
