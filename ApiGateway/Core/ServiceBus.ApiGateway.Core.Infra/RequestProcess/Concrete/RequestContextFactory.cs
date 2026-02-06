using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete
{
    public static class RequestContextFactory
    {
        public static RequestContext CreateRequestContext(this HttpContext httpContext)
        {

            var requestContext = new RequestContext(httpContext.Request.Headers
                , httpContext.Response.Headers, RequestConnectionInfo.GetConnectionInfo(httpContext.Connection), httpContext.RequestServices)
            {
                Items = new Dictionary<object, object>()
            };

            foreach (var httpContextItem in httpContext.Items.Where(a => a.Key != "BodyBytes"))
                requestContext.Items.TryAdd(httpContextItem.Key, httpContextItem.Value);

            httpContext.Items.TryGetValue("BodyBytes", out var bodyBytes);
            requestContext.Request.Body = (byte[])bodyBytes;

            httpContext.Items.TryGetValue("BigReq", out var bigReq);
            if (bigReq != null && (bool)bigReq)
                requestContext.Request.BigRequest = true;

            requestContext.TraceIdentifier = new Guid().ToString();
            requestContext.Request.Import(httpContext.Request);
            requestContext.Response.ContentType = httpContext.Response.ContentType;
            requestContext.Response.StatusCode = httpContext.Response.StatusCode;

            return requestContext;

        }

        public static void SetHttpContext(this HttpContext httpContext, RequestContext requestContext)
        {

            foreach (var keyValuePair in requestContext.Response.Headers)
                httpContext.Response.Headers.TryAdd(keyValuePair.Key, keyValuePair.Value);

            httpContext.Response.ContentType = requestContext.Response.ContentType;
            httpContext.Response.StatusCode = requestContext.Response.StatusCode;

        }

        public static RequestContext CreateContextFromQueue(QueueRequestMessageModel messageModel)
        {
            var requestHeaders = new HeaderDictionary();
            var connectionInfo = new RequestConnectionInfo();
            foreach (var item in messageModel.Headers)
                requestHeaders.Add(new KeyValuePair<string, StringValues>(item.Key, item.Value));
            if (messageModel.Headers.Any(h => h.Key.ToLower() == "clientip"))
            {
                var ip = messageModel.Headers.First(h => h.Key.ToLower() == "clientip").Value;
                connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
                connectionInfo.RemotePort = 1;
                connectionInfo.LocalIpAddress = IPAddress.Parse(ip);
                connectionInfo.RemoteIpAddress = IPAddress.Parse(ip);
            }
            else
            {
                connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
                connectionInfo.RemotePort = 1;
                connectionInfo.LocalIpAddress = IPAddress.Parse("127.0.0.1");
                connectionInfo.RemoteIpAddress = IPAddress.Parse("127.0.0.1");
            }


            var context = new RequestContext(requestHeaders, new HeaderDictionary(), connectionInfo, true)
            {
                Items = new Dictionary<object, object>()
            };
            if (messageModel.Headers.Any(h => h.Key.ToLower() == "querystring"))
            {
                var query = messageModel.Headers.First(h => h.Key.ToLower() == "querystring").Value;
                context.Request.QueryString = new QueryString(query);
            }
            else
                context.Request.QueryString = new QueryString("");

            context.Request.Scheme = "tcp";
            context.Request.Host = new HostString("Queue", 61616);
            context.TraceIdentifier = Guid.NewGuid().ToString();
            context.Request.Path = PathString.FromUriComponent(messageModel.Route);
            context.Request.Method = messageModel.Method;
            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(messageModel.Body));

            context.Request.Body = body;
            return context;
        }

        public static RequestContext CreateRequestContextFormKafka(KafkaMessageModel messageModel, IServiceProvider serviceProvider)
        {
            var requestHeaders = new HeaderDictionary();
            var connectionInfo = new RequestConnectionInfo();
            foreach (var item in messageModel.Headers)
                requestHeaders.Add(new KeyValuePair<string, StringValues>(item.Key, item.Value));

            if (messageModel.Headers.Any(h => h.Key.ToLower() == "clientip"))
            {
                var ip = messageModel.Headers.First(h => h.Key.ToLower() == "clientip").Value;
                connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
                connectionInfo.RemotePort = 1;
                connectionInfo.LocalIpAddress = IPAddress.Parse(ip);
                connectionInfo.RemoteIpAddress = IPAddress.Parse(ip);
            }
            else
            {

                connectionInfo.Id = Guid.NewGuid().ToString("N").Substring(0, 7);
                connectionInfo.RemotePort = 1;
                connectionInfo.LocalIpAddress = IPAddress.Parse("127.0.0.1");
                connectionInfo.RemoteIpAddress = IPAddress.Parse("127.0.0.1");
            }

            var context = new RequestContext(requestHeaders, new HeaderDictionary(), connectionInfo, serviceProvider)
            {
                Items = new Dictionary<object, object>()
            };
            if (messageModel.Headers.Any(h => h.Key.ToLower() == "querystring"))
            {
                var query = messageModel.Headers.First(h => h.Key.ToLower() == "querystring").Value;
                context.Request.QueryString = new QueryString(query);
            }
            else
                context.Request.QueryString = new QueryString("");

            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(messageModel.Content));

            context.Request.Body = body;
            context.Request.ContentType = "application/json";
            context.Request.Scheme = "event";
            context.Request.Host = new HostString("Kafka", 9092);
            context.TraceIdentifier = Guid.NewGuid().ToString();
            context.Request.Path = PathString.FromUriComponent(messageModel.Route);
            context.Request.Method = "POST";

            return context;
        }
    }


}
