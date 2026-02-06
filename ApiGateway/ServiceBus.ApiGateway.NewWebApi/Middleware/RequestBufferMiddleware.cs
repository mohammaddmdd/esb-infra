using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Observability;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class RequestBufferMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger _logger;
        public RequestBufferMiddleware(ILogger<RequestBufferMiddleware> logger, RequestDelegate next)
        {
            _logger = logger;
            _next = next;

        }
        public async Task Invoke(HttpContext httpContext)
        {
			using var activity = ObservabilityHelper.AddToTrace("RequestBufferMiddleware", ActivityKind.Internal, tracePriority: ActivityPriority.Low);
			_logger.LogDebug($"Try to buffer request.");
            byte[] bodyBytes = new byte[] { };
            try
            {
                if(httpContext.Request.ContentLength > SystemSettings.RequestManagerOptions.MaxIncommingRequestLength)
				    httpContext.Items.Add("BigReq", true);

				if (SystemSettings.RequestManagerOptions.ServicesWithBigFiles
                .Split(",")
                .Select(a => a.ToLower())
                .Contains(httpContext.Request.Path.Value.Trim('/')
                .ToLower()))
                {
                    _logger.LogWarning($"IncommingContentLength is more than {SystemSettings.RequestManagerOptions.MaxIncommingRequestLength}.");
                    await AddBodyBytesAndInvokeNext(httpContext, new byte[] { });
                    return;
                }


                if (SystemSettings.RequestManagerOptions.ServicesWithBigFilesWithDigitalSign
                    .Split(",")
                    .Select(a => a.ToLower())
                    .Contains(httpContext.Request.Path.Value.Trim('/')
                    .ToLower()))
                {

                    if (!string.IsNullOrWhiteSpace(httpContext.Request?.ContentType) && httpContext.Request.ContentType.ToLower().Contains("urlencoded"))
                    {
						httpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
						await httpContext.Response.WriteAsync("Unsupported big ContentType urlencoded");
						return;
					}

                    httpContext?.Request?.EnableBuffering();

                    if (!string.IsNullOrWhiteSpace(httpContext.Request.ContentType) &&
                    httpContext.Request.ContentType.ToLower().Contains("multipart"))
                    {
                        _logger.LogWarning($"multipart IncommingContentLength is more than {SystemSettings.RequestManagerOptions.MaxIncommingRequestLength}.");
                        await AddBodyBytesAndInvokeNext(httpContext, new byte[] { });
                        return;
                    }

                    var requestBodyInBytes = await httpContext.Request.BodyReader.ReadAsync();
                    httpContext.Request.BodyReader.AdvanceTo(requestBodyInBytes.Buffer.Start, requestBodyInBytes.Buffer.End);
                    httpContext.Items.Add("RequestBodyInBytes", requestBodyInBytes.Buffer.FirstSpan.ToArray());
                    httpContext.Request.Body.Position = 0;
                    await AddBodyBytesAndInvokeNext(httpContext, new byte[] { });
                    return;
                }


                if (httpContext.Request.ContentLength == null || httpContext.Request.ContentLength < SystemSettings.RequestManagerOptions.MaxIncommingRequestLength)
                {
                    bodyBytes = await ReadToEnd(httpContext.Request.Body);
                    await AddBodyBytesAndInvokeNext(httpContext, bodyBytes);
                    return;
                }
                else
				{
					httpContext.Response.StatusCode = (int)HttpStatusCode.Forbidden;
					await httpContext.Response.WriteAsync("Content Length Exc");
                    return; 
				}

                   
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Method: {httpContext.Request.Method}, " +
                    $"Path: {httpContext.Request.Path}, " +
                    $"ContentLength: {httpContext.Request.ContentLength}, " +
                    $"ContentType: {httpContext.Request.ContentType}, " +
                    $"Host: {httpContext.Request.Host}, " +
                    $"PathBase: {httpContext.Request.PathBase}, " +
                    $"RouteValues: {httpContext.Request.QueryString}");
				activity.AddActivityException(ex);
			}
        }

        private async Task AddBodyBytesAndInvokeNext(HttpContext httpContext, byte[] bodyBytes)
        {
            httpContext.Items.Add("BodyBytes", bodyBytes);

            await _next(httpContext);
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


    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class RequestBufferMiddlewareExtensions
    {
        public static IApplicationBuilder UseRequestBufferMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<RequestBufferMiddleware>();
        }
    }
}
