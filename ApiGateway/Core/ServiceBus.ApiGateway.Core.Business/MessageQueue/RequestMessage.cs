using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.MessageQueue
{
    [Serializable]
    public class RequestMessage
    {
        public string Id { get; set; }
        public HttpMethodType HttpMethod { get; set; }
        public string ContentType { get; set; }
        public string AcceptEncoding { get; set; }
        public string ContentEncoding { get; set; }
        public string ApiKey { get; set; }
        public string ClientIP { get; set; }
        public byte[] BodyBytes { get; set; }
        public Dictionary<string, string[]> Headers { get; set; }
        public Uri Uri { get; set; }
        public int? ServerPort { get; set; }
        public int ClientId { get; set; }


        /*public async Task<ResponseMessage> GetResponse(RequestMessage requestMessage)
        {
            (DispatcherMessage dispatcherMessage, SubscriptionApiModel subscriptionApiModel) = await CheckAccess(requestMessage, requestManager);
            ResponseMessage responseMessage = await dispatcher.SendRequestToEndpointAsync(dispatcherMessage);
            if (responseMessage.IsSuccessStatusCode)
            {
                await incrementThrottleHandler.HandlerAsync(subscriptionApiModel, dispatcherMessage.ModuleSection, responseMessage.RequestUrl);
            }
            return responseMessage;

            return null;
        }


        private async Task<(DispatcherMessage dispatcherMessage, Models.SubscriptionApiModel subscriptionApiModel)> CheckAccess(RequestMessage requestMessage, IRequestManager requestManager)
        {
            ClientModel client = await requestManager.GetClientByApiKeyAsync(requestMessage.ApiKey);
            if (client == null)
            {
                //throw ServiceBusClientException.NotFoundActiveClient(requestMessage.ApiKey);
            }

            (ModuleModel module, ModuleApiModel moduleApi) =
                await requestManager.CheckRouting(requestMessage.Uri, requestMessage.HttpMethod);
            (EndPointModel endPointModel, SubscriptionApiModel subscriptionApiModel) =
                await requestManager.CheckServiceAccess(module, client, moduleApi, requestMessage.Uri, requestMessage.ClientIP, requestMessage.ServerPort);

            var dispatcherMessage = new DispatcherMessage()
            {
                Id = requestMessage.Id,
                HttpMethod = requestMessage.HttpMethod,
                ContentType = requestMessage.ContentType,
                AcceptEncoding = requestMessage.AcceptEncoding,
                ContentEncoding = requestMessage.ContentEncoding,
                BodyBytes = requestMessage.BodyBytes,
                RequestHeaders = requestMessage.Headers,
                EndPointModel = endPointModel,
                ModuleType = module.ModuleType,
                SoapTargetNamespace = module.SoapTargetNamespace,
                SoapOutputTag = moduleApi.SoapOutputTag,
                SoapModuleApiReplaceItems = moduleApi.SoapModuleApiReplaceItems,
                ModuleSection = module.ModuleSection,
                ESBConnectionType = module.ESBConnectionType,
                OutPutTransformHeaders = module.TransformHeaders.Where(h => h.HeaderType == HeaderType.Output).ToList(),
                ApiKey = requestMessage.ApiKey,
                ClientId = requestMessage.ClientId
            };

            return (dispatcherMessage, subscriptionApiModel);
        }*/
    }
}
