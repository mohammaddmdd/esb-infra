using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Simulator.Shared.Models.QueueModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simulator.Shared.Models.ContextModels
{
    public static class RequestContextFactory
    {
        public static async Task<RequestContext> CreateRequestContext(this HttpContext httpContext)
        {

            var requestContext = new RequestContext(httpContext.Request.Headers
                , httpContext.Response.Headers, httpContext.RequestServices)
            {
                Items = new Dictionary<object, object>()
            };

            foreach (var httpContextItem in httpContext.Items)
                requestContext.Items.TryAdd(httpContextItem.Key, httpContextItem.Value);

            requestContext.Request.Body = await ReadToEnd(httpContext.Request.Body);

            requestContext.TraceIdentifier = new Guid().ToString();
            requestContext.Request.Path = httpContext.Request.Path;
            requestContext.Request.PathBase = httpContext.Request.PathBase;
            requestContext.Request.Method = httpContext.Request.Method;
            requestContext.Request.ContentType = httpContext.Request.ContentType;
            requestContext.Request.Scheme = httpContext.Request.Scheme;
            requestContext.Request.Host = httpContext.Request.Host;
            requestContext.Response.ContentType = httpContext.Response.ContentType;
            requestContext.Response.StatusCode = httpContext.Response.StatusCode;
            requestContext.Request.IsHttps = httpContext.Request.IsHttps;
            requestContext.Request.Protocol = httpContext.Request.Protocol;
            requestContext.Request.QueryString = httpContext.Request.QueryString;

            return requestContext;
        }

        public static async Task SetHttpContext(this HttpContext httpContext, RequestContext requestContext)
        {
            foreach (var keyValuePair in requestContext.Response.Headers)
            {
                httpContext.Response.Headers.TryAdd(keyValuePair.Key, keyValuePair.Value);
            }

            httpContext.Response.ContentType = requestContext.Response.ContentType;
            httpContext.Response.StatusCode = requestContext.Response.StatusCode;
        }

        public static RequestContext CreateContextFromQueue(QueueRequestMessageModel messageModel)
        {

            var requestHeaders = new HeaderDictionary();
            if (messageModel.Headers != null)
                foreach (var item in messageModel.Headers)
                    requestHeaders.Add(new KeyValuePair<string, StringValues>(item.Key, item.Value));

            var context = new RequestContext(requestHeaders
               , new HeaderDictionary(), null)
            {
                Items = new Dictionary<object, object>()
            };

            if (messageModel.Headers != null)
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
            context.Request.Path = messageModel.Route;
            context.Request.Method = messageModel.Method;
            var body = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(messageModel.Body));

            context.Request.Body = body;
            context.Items.Add("BodyBytes", body);
            return context;
        }

        public async static Task<byte[]> ReadToEnd(Stream stream)
        {
            long originalPosition = 0;

            if (stream.CanSeek)
            {
                originalPosition = stream.Position;
                stream.Position = 0;
            }

            try
            {
                byte[] readBuffer = new byte[4096];

                int totalBytesRead = 0;
                int bytesRead;

                while ((bytesRead = await stream.ReadAsync(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
                {
                    totalBytesRead += bytesRead;

                    if (totalBytesRead == readBuffer.Length)
                    {
                        int nextByte = stream.ReadByte();
                        if (nextByte != -1)
                        {
                            byte[] temp = new byte[readBuffer.Length * 2];
                            Buffer.BlockCopy(readBuffer, 0, temp, 0, readBuffer.Length);
                            Buffer.SetByte(temp, totalBytesRead, (byte)nextByte);
                            readBuffer = temp;
                            totalBytesRead++;
                        }
                    }
                }

                byte[] buffer = readBuffer;
                if (readBuffer.Length != totalBytesRead)
                {
                    buffer = new byte[totalBytesRead];
                    Buffer.BlockCopy(readBuffer, 0, buffer, 0, totalBytesRead);
                }
                return buffer;
            }
            finally
            {
                if (stream.CanSeek)
                {
                    stream.Position = originalPosition;
                }
            }
        }
    }
}
