using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace External.Test.Unit.Infrastructure
{
    public class MockExceptionHandlerV08
    {
        public static async Task HandleExceptionAsync(Exception exception, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            Message resultMessage;

            switch (exception)
            {
                case MediatorException mediatorException:
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    resultMessage = await requestManager.GetResultMessageByRsCode(mediatorException.RsCode);
                    dispatcherMessage.ContentType = "application/json";
                    await WriteAsync(dispatcherMessage, requestManager, resultMessage, mediatorException.ErrorList);
                    break;

                default:
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    await WriteAsync(dispatcherMessage, requestManager, resultMessage);
                    break;
            }
        }

        private static async Task WriteAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Message resultMessage, List<ErrorItem> errorList = null)
        {
            var rsCode = resultMessage?.RsCode ?? 0;
            var message = resultMessage?.FaMessage ?? "";

            if (errorList == null)
            {
                dispatcherMessage.EndPointResponse = new
                {
                    RsCode = rsCode,
                    Message = message,
                    IsSuccess = false
                }.ToJson();
                return;
            }


            foreach (var error in errorList)
                error.Desc = string.IsNullOrWhiteSpace(error.Desc) ? (await requestManager.GetResultMessageByRsCode(error.Code)).FaMessage : error.Desc;

            dispatcherMessage.EndPointResponse = new
            {
                RsCode = rsCode,
                Message = message,
                IsSuccess = false,
                ErrorList = errorList.Select(a =>
                {
                    if (a is ErrorItemWithValue eWithValue)
                        return new ErrorItemWithValue
                        {
                            Code = eWithValue.Code,
                            Desc = eWithValue.Desc,
                            ParamName = eWithValue.ParamName,
                            ParamPath = eWithValue.ParamPath,
                            Values = eWithValue.Values
                        };

                    return new ErrorItemWithValue
                    {
                        Code = a.Code,
                        Desc = a.Desc,
                        ParamName = a.ParamName,
                        ParamPath = a.ParamPath,
                        Values = null
                    };

                })
            }.ToJson();
        }
    }
}
