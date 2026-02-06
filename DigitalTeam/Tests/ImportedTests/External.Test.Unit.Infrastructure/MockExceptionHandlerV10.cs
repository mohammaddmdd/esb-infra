using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Test.Unit.Shared.Models;

namespace External.Test.Unit.Infrastructure
{
    public class MockExceptionHandlerV10
    {
        public static async Task HandleExceptionAsync(Exception exception, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            Message resultMessage;
            switch (exception)
            {
                case MediatorException _mediatorException:
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    await WriteAsync(_mediatorException.RsCode, _mediatorException.Message, requestManager, dispatcherMessage);
                    break;

                default:
                    dispatcherMessage.ContentType = "text/xml; charset=utf-8";
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    await WriteAsync(resultMessage.RsCode, resultMessage.FaMessage, requestManager, dispatcherMessage);
                    break;
            }
        }

        private static async Task WriteAsync(int rsCode, string message, IRequestManager requestManager, DispatcherMessage dispatcherMessage)
        {
            if (message.Contains("exception", StringComparison.OrdinalIgnoreCase))
            {
                var unknownMessage = await requestManager.GetResultMessageByRsCode(0);
                message = unknownMessage.FaMessage;
            }

            var result = AhkamError.Set(rsCode, message).ToJson();

            dispatcherMessage.EndPointResponse = $@"<SignedOutput>{result}</SignedOutput>";
        }
    }

    public class AhkamError
    {
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public static AhkamError Set(int code, string message)
        {
            return new AhkamError()
            {
                ErrorCode = code,
                ErrorMessage = message
            };
        }
    }
}
