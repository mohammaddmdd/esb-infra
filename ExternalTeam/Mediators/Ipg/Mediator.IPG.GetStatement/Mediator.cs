using System;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Mediator.IPG.GetStatement.Models;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.IPG.GetStatement
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();

                var outputRequest = OutputRequest.Set(inputRequest);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ConvertToBytes();
                dispatcherMessage.ContentType = "text/xml";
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
                var endpointResponse = dispatcherMessage.EndPointResponse;
                if (string.IsNullOrWhiteSpace(endpointResponse))
                    throw new MediatorException("IPGResponseIsEmpty", 4129);

                var responseBody = await endpointResponse.XmlDeserialize<Response>();
                if (responseBody?.Body?.GetStatementResponse?.GetStatementResult is null)
                    throw new MediatorException("IPGResponseIsNull", 4129);

                var response = responseBody.Body.GetStatementResponse.GetStatementResult;

                var message = response.IsSuccess ? await requestManager.GetResultMessageByRsCode(1) : await requestManager.GetResultMessageByTitle(response.Result);
                if (message.RsCode == 0 && !string.IsNullOrEmpty(response?.Message))
                    message.FaMessage = response.Message;

                dispatcherMessage.EndPointResponse = Result.Set(message, response).ToJson();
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
    }
}