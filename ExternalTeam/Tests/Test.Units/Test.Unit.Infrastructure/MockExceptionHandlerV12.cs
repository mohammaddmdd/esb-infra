using Newtonsoft.Json;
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
using Test.Unit.Shared.Models;

namespace Test.Unit.Infrastructure
{
    public class MockExceptionHandlerV12
    {
        public static async Task HandleExceptionAsync(Exception exception, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            Message resultMessage;

            switch (exception)
            {
                case MediatorException _mediatorException:
                    dispatcherMessage.StatusCode = HttpStatusCode.BadRequest;
                    _mediatorException.RsCode = _mediatorException.RsCode == 0 ? 300 : _mediatorException.RsCode;
                    resultMessage = await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", _mediatorException.RsCode.ToSafeString());
                    dispatcherMessage.ContentType = "application/json";
                    await WriteAsync(dispatcherMessage, requestManager, resultMessage, _mediatorException.RsCode, _mediatorException.ErrorList);
                    break;

                default:
                    dispatcherMessage.ContentType = "application/json";
                    dispatcherMessage.StatusCode = HttpStatusCode.InternalServerError;
                    resultMessage = await requestManager.GetResultMessageByRsCode(0);
                    await WriteAsync(dispatcherMessage, requestManager, resultMessage);
                    break;
            }
        }

        public async static Task<ResultV12> SetEsbStandard(Exception ex, DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            await HandleExceptionAsync(ex, dispatcherMessage, requestManager);
            return JsonConvert.DeserializeObject<ResultV12>(dispatcherMessage.EndPointResponse);
        }

        private static async Task WriteAsync(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Message resultMessage, int rsCode = 300, List<ErrorItem> errorList = null)
        {
            dispatcherMessage.EndPointResponse = new ResultV12
            {
                ReturnValue = false,
                HasError = true,
                Errors = errorList != null ? (await Task.WhenAll(errorList.Select(async e => new Error()
                {
                    ErrorCd = e.Code.ToString(),
                    ErrorDsc = !string.IsNullOrWhiteSpace(e.ParamName) ? e.ParamName : (!string.IsNullOrWhiteSpace(e.Desc) ? e.Desc : (await requestManager.GetThirdPartyResultMessages("CbiBusinessAccount", e.Code.ToString())).FaMessage)
                }))).ToList() : new List<Error>() { new Error() { ErrorCd = rsCode.ToString(), ErrorDsc = resultMessage.FaMessage } }
            }.ToJson();
        }
    }

    public class ResultV12
    {
        public bool ReturnValue { get; set; }
        public bool HasError { get; set; }
        public List<Error> Errors { get; set; }
    }

    public class Error
    {
        public string ErrorCd { get; set; }
        public string ErrorDsc { get; set; }
    }
}
