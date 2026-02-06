using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.Log;
using System.Linq;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    //public class RequestMessageHandler : IRequestMessageHandler
    //{
    //    private readonly ILogger logger;
    //    private readonly ILogicalThreadDictionary logicalThreadDictionary;
    //    private readonly IPublisher publisher;
    //    private readonly IDispatcher dispatcher;
    //    private readonly IRequestManager requestManager;
    //    private readonly IncrementThrottleHandler incrementThrottleHandler;

    //    public RequestMessageHandler(
    //        IDispatcher dispatcher,
    //        IPublisher publisher,
    //        ILogger<RequestMessageHandler> logger,
    //        ILogicalThreadDictionary logicalThreadDictionary,
    //        IRequestManager requestManager,
    //        IncrementThrottleHandler incrementThrottleHandler)
    //    {
    //        this.logger = logger;
    //        this.logicalThreadDictionary = logicalThreadDictionary;
    //        this.publisher = publisher;
    //        this.dispatcher = dispatcher;
    //        this.requestManager = requestManager;
    //        this.incrementThrottleHandler = incrementThrottleHandler;
    //    }
    //    public async Task AsyncHandlerAsync(RequestMessage requestMessage)
    //    {
    //        using (logicalThreadDictionary.Set(Constants.RequestMessageId, " - RMId " + requestMessage.Id))
    //        {
    //            logger?.AsyncHandleRequestMessage();

    //            try
    //            {
    //                ResponseMessage responseMessage = await GetResponse(requestMessage);

    //                logger?.AsyncResponseMessageSendToQueue(responseMessage, requestMessage.ApiKey);

    //                await publisher.SendAsync(responseMessage, requestMessage.ApiKey);
    //            }
    //            catch (Exception ex)
    //            {
    //                logger?.RequestMessageHandlerError(ex);
    //            }
    //        }
    //    }

    //    public async Task<ResponseMessage> RPCHandlerAsync(RequestMessage requestMessage)
    //    {
    //        using (logicalThreadDictionary.Set(Constants.RequestMessageId, " - RMId " + requestMessage.Id))
    //        {
    //            logger?.RPCHandleRequestMessage();
    //            try
    //            {
    //                ResponseMessage responseMessage = await GetResponse(requestMessage);

    //                logger?.RPCResponseMessageSendToQueue(responseMessage);

    //                return responseMessage;
    //            }
    //            catch (Exception ex)
    //            {
    //                logger?.RequestMessageHandlerError(ex);
    //                throw;
    //            }
    //        }
    //    }

    //    private async Task<ResponseMessage> GetResponse(RequestMessage requestMessage)
    //    {
    //        (DispatcherMessage dispatcherMessage, SubscriptionApiModel subscriptionApiModel) = await CheckAccess(requestMessage, requestManager);
    //        ResponseMessage responseMessage = await dispatcher.SendRequestToEndpointAsync(dispatcherMessage);
    //        if (responseMessage.IsSuccessStatusCode)
    //        {
    //            await incrementThrottleHandler.HandlerAsync(subscriptionApiModel, dispatcherMessage.ModuleSection, responseMessage.RequestUrl);
    //        }
    //        return responseMessage;
    //    }

    //    private async Task<(DispatcherMessage dispatcherMessage, SubscriptionApiModel subscriptionApiModel)> CheckAccess(RequestMessage requestMessage, IRequestManager requestManager)
    //    {
    //        ClientModel client = await requestManager.GetClientByApiKeyAsync(requestMessage.ApiKey);

    //        var module = await requestManager.CheckRouting(requestMessage.HttpMethod);
    //        var moduleApi = module.ModuleApis.FirstOrDefault();

    //        (EndPointModel endPointModel, SubscriptionApiModel subscriptionApiModel) =
    //            await requestManager.GetClientServiceAccess(module, client,requestMessage.Uri, requestMessage.ClientIP, requestMessage.ServerPort);

    //        var dispatcherMessage = new DispatcherMessage()
    //        {
    //            Id = requestMessage.Id,
    //            HttpMethod = requestMessage.HttpMethod,
    //            ContentType = requestMessage.ContentType,
    //            AcceptEncoding = requestMessage.AcceptEncoding,
    //            ContentEncoding = requestMessage.ContentEncoding,
    //            BodyBytes = requestMessage.BodyBytes,
    //            RequestHeaders = requestMessage.Headers,
    //            EndPointModel = endPointModel,
    //            ModuleType = module.ModuleType,
    //            SoapTargetNamespace = module.SoapTargetNamespace,
    //            SoapOutputTag = moduleApi.SoapOutputTag,
    //            SoapModuleApiReplaceItems = moduleApi.SoapModuleApiReplaceItems,
    //            ModuleSection = module.ModuleSection,
    //            ESBConnectionType = module.ESBConnectionType,
    //            OutPutTransformHeaders = module.TransformHeaders.Where(h => h.HeaderType == HeaderType.Output).ToList(),
    //            ApiKey = requestMessage.ApiKey,
    //            ClientId = requestMessage.ClientId,
    //            IrreversibleMediator = moduleApi.IrreversibleMediator
    //        };

    //        return (dispatcherMessage, subscriptionApiModel);
    //    }
    //}
}
