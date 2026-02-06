//using ServiceBus.ApiGateway.Core.Business.Models;
//using ServiceBus.ApiGateway.Core.Business.MessageQueue;
//using ServiceBus.ApiGateway.Core.Business.RequestHandler;
//using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Net;
//using System.Text;
//using System.Threading.Tasks;
//using Owin.Hosting.Queue;

//namespace ServiceBus.ApiGateway.Business.RequestHandler
//{
//    public class OwinQueueRequestHandler : IRequestHandler
//    {
//        private readonly IPublisher _publisher;

//        public OwinQueueRequestHandler(IPublisher publisher)
//        {
//            _publisher = publisher;
//        }

//        public async Task HandlerAsync(RedirectContext redirectContext)
//        {
//            QueueRequest queueRequest = new QueueRequest
//            {
//                //Body = redirectContext.RequestInfo.Body,
//                Method = redirectContext.RequestInfo.HttpMethod.ToString(),
//                Uri = new Uri(redirectContext.EndPoint.EndPointUri + redirectContext.EndPoint.MethodName),
//                Headers = redirectContext.RequestInfo.Headers
//            };

//            QueueResponse queueResponse = await _publisher.RequestAsync<QueueRequest, QueueResponse>(queueRequest, QueueNames.Module(redirectContext.Module.ModuleSection));

//            redirectContext.ResponseMessage.Content = queueResponse.Body;
//            if (queueResponse.Headers.ContainsKey("Content-Type"))
//            {
//                redirectContext.ResponseMessage.ContentType = queueResponse.Headers["Content-Type"]?.First();
//            }
//            redirectContext.ResponseMessage.HttpStatusCode = queueResponse.StatusCode;
//        }
//    }
//}