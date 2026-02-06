using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.Handlers.Interface;
using System;
using System.IO;
using System.Linq;
using System.Text;

namespace ServiceBus.ApiGateway.NewWebApi.Helper
{
    public static class RequestContextExtension
    {
        public static string[] GetValue(this IHeaderDictionary headerDictionary, string key)
        {
            var getResult = headerDictionary.TryGetValue(key, out var values);
            if (getResult)
                return values.ToArray();
            else
                return new string[] { };
        }

        public static bool ValidateHeaderByKeyValue(this RequestContext context, IHeadersHandler headersHandler, string key, string value)
        {
            var requestResponse = context.GetRequestResponse();
            var requestHeaders = headersHandler.ComputeRequestHeaders(requestResponse, context);

            return requestHeaders.Any(a => a.Key == key && a.Value.FirstOrDefault() == value);

        }

        public static bool ValidateHeaderByKeyValue(this RequestContext context, string key, string value)
        {
            if (context.Request.Headers.TryGetValue(key, out var headers))
                return headers.Any(a => a.Equals(value, StringComparison.OrdinalIgnoreCase));
            return false;
        }

        public static byte[] GetRequestBodyByte(this HttpContext context)
        {
            var bodyBytes = context.Items.GetValue("BodyBytes");
            //BinaryFormatter bf = new BinaryFormatter();
            //using MemoryStream ms = new MemoryStream();
            //bf.Serialize(ms, bodyBytes);
            return (byte[])bodyBytes;
        }

        public static byte[] ReadToEnd(Stream stream)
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

                while ((bytesRead = stream.Read(readBuffer, totalBytesRead, readBuffer.Length - totalBytesRead)) > 0)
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

        public static void ConvertToStream(this Stream stream, string content)
        {
            var byteArray = Encoding.UTF8.GetBytes(content);
            MemoryStream memoryStream = new MemoryStream(byteArray);
            memoryStream.WriteTo(stream);
        }


        public static RequestResponseModel GetRequestResponse(this RequestContext context)
        {
            return (RequestResponseModel)context.RequestResponse;
        }


        public static int GetServiceBusVersion(this RequestContext context)
        {
            try
            {
                //if (((RequestResponseModel)context.RequestResponse).RequestHeaders != null && ((RequestResponseModel)context.RequestResponse).RequestHeaders.ContainsKey("accept-version"))
                //    context.Request.Headers["accept-version"] = ((RequestResponseModel)context.RequestResponse).RequestHeaders["accept-version"];

                if (((RequestResponseModel)context.RequestResponse).RequestHeaders != null)
                {
                    var acceptVersion = (((RequestResponseModel)context.RequestResponse).RequestHeaders.FirstOrDefault(x => x.Key.Equals("accept-version", StringComparison.OrdinalIgnoreCase)));

                    if (!string.IsNullOrWhiteSpace(acceptVersion.Key))
                        context.Request.Headers["accept-version"] = acceptVersion.Value[0];
                }



                var acceptVersionHeader = context.Request.Headers["Accept-Version"].ToSafeString();

                if (string.IsNullOrWhiteSpace(acceptVersionHeader))
                {
                    var module = context.GetRequestResponse()?.Module;
                    acceptVersionHeader = module?.StaticHeaders?.FirstOrDefault(h => h.OutgoingName.Equals("accept-version", StringComparison.OrdinalIgnoreCase))?.Value;
                }
                return acceptVersionHeader.ToSafeInt(1);
            }
            catch (Exception)
            {
                return 1;
            }

            //return context.Request.Headers["Accept-Version"].ToEnum<ServiceBusVersion>();
        }

    }
}
