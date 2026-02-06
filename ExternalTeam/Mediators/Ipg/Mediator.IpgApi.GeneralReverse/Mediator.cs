using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.IpgApi.GeneralReverse.Models;
using Mediator.IpgApi.GeneralReverse.Helpers;
using Mediator.IpgApi.GeneralReverse.Shared;

namespace Mediator.IpgApi.GeneralReverse
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var internalRequest = dispatcherMessage.GetExtraValue<string>($@"REQUEST-{dispatcherMessage.GetMediatorName()}");

                var inputBody = string.IsNullOrEmpty(internalRequest) ? dispatcherMessage.BodyBytes.ConvertToString() : internalRequest;

                var inputRequest = inputBody.JsonDeserialize<InputRequest>();
                
                var outputRequest = OutputRequest.Create(inputRequest);

                HeadersHelper.AddHeader(dispatcherMessage, "RequestGUID", dispatcherMessage.RequestId);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue("reverseTid",inputRequest.TransactionId);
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
                if (string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                    throw new MediatorException("IPGReverseResNull", (int)RsCodeType.UnknownError);
                
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();

                if (response == null)
                    throw new MediatorException("IPGReverseResNullAfterDeserialize", (int)RsCodeType.UnknownError);

                var message = await requestManager.GetResultMessageByRsCode(response.RsCode);
                var tid = dispatcherMessage.GetExtraValue<string>("reverseTid");
                dispatcherMessage.EndPointResponse = Result.Create(message, response, tid).ToJson();
                dispatcherMessage.ContentType = "application/json";

                dispatcherMessage.SetExtraValue($@"RESPONSE-{dispatcherMessage.GetMediatorName()}", dispatcherMessage.EndPointResponse);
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
    }
}
