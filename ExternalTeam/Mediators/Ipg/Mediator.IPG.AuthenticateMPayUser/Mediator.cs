using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.IPG.AuthenticateMPayUser.Models;
using Mediator.IPG.AuthenticateMPayUser.Shared;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.AuthenticateMPayUser
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var outputRequest = OutputRequest.Create(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = MediatorConst.XmlContentType;
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                var endpointResponse = dispatcherMessage.EndPointResponse;
                if (string.IsNullOrWhiteSpace(endpointResponse))
                    throw new MediatorException("IPGResponseIsEmpty", (int)RsCodeType.InvalidServerResponse);

                var response = (await endpointResponse?.XmlDeserialize<Response>())?.Body?.AuthenticateMPayUserResponse?.AuthenticateMPayUserResult;

                if (response is null)
                    throw new MediatorException("IPGResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult) : await requestManager.GetResultMessageByTitle(response.Result);

                var result = Result.Create(message, response.IsSuccess ? response : null);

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
    }
}
