using Microsoft.Extensions.Logging;
using Mediators.AutoNovin.Save.Models;
using Mediators.AutoNovin.Save.Helpers;
using Mediators.AutoNovin.Save.Shared;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.AutoNovin.ImportedElectric.Validation
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>("AutoNovinToken");
                if (string.IsNullOrEmpty(token))
                    throw new MediatorException("AutoNovinTokenIsNull", (int)RsCodeType.UnknownError);

                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<List<InputRequest>>();
                if (inputRequest == null || !inputRequest.Any())
                    throw new MediatorException("InputNotValid", (int)RsCodeType.UnknownError);

                var outputRequestList = inputRequest.Select(OutputRequest.Create).ToList();
               
                CalculateHeader(dispatcherMessage, token);

                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SecondaryBodyBytes = outputRequestList.ToSafeJson().ConvertToBytes();
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                    message = await requestManager.GetResultMessageByRsCode(1);
                else
                    message = await requestManager.GetResultMessageByRsCode(0);

                var result = Result.Create(message);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        private static void CalculateHeader(DispatcherMessage dispatcherMessage,string token)
        {           
            var headersKeyValues = new Dictionary<string, string>
            {
                { "Authorization", token},
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersKeyValues);
        }
    }
}
