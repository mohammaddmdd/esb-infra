using System;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using SharedLibrary_Temp;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.BTS.Contracts.Transactions.Commands;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net;

namespace ServiceBus.ApiGateway.BTS.ProcessByQueue
{
    public class BtsMessageHandler
    {
        #region properties & constructors
        private const string WrongAddress = "آدرس اندپوینت درخواستی اشتباه است";
        private const string NotSupportedOperation = "عملیات نامعتبر است";
        private const string ErrorInServiceCall = "خطا در فراخوانی سرویس";

        private ControllerContainer _controllerContainer;
        private ILogger<BtsMessageHandler> _logger;

        public BtsMessageHandler(ControllerContainer controllerContainer, ILogger<BtsMessageHandler> logger)
        {
            _controllerContainer = controllerContainer;
            _logger = logger;
        }
        #endregion

        public async Task<string> Handle(DispatcherMessageHttpReq message, IServiceScope scope)
        {
           try
            {
                if (OperationNotSupported(message.HttpMethod, message.EndPointModel.EndPointUri))
                    return GetFailedResponse(message.RequestId, NotSupportedOperation);

                var (isInputValid, objectToProcess, methodinfo, type) = ValidateMessageAndExtract(message);
                if (!isInputValid)
                    return GetFailedResponse(message.RequestId, WrongAddress);
               
                var controllerInstance = scope.ServiceProvider.GetRequiredService(type);
                var taskResult = methodinfo.Invoke(controllerInstance, new object[1] { objectToProcess });

                var result = await ValidateResponseAndExtract(taskResult);
                if (!result.isValid)
                    return GetFailedResponse(message.RequestId, NotSupportedOperation);

                return new ResponseMessage
                {
                    HttpStatusCode = (int)HttpStatusCode.OK,
                    IsSuccessStatusCode = true,
                    RequestId = message.RequestId,
                    Content = JsonConvert.SerializeObject(result.result),
                }.ToJson();
              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"{ErrorInServiceCall} - {ex.Message}");

                return new ResponseMessage
                {
                    HttpStatusCode = (int)HttpStatusCode.InternalServerError,
                    IsSuccessStatusCode = false,
                    RequestId = message.RequestId,
                    Content = new
                    {
                        RsCode = 0,
                        Message = ErrorInServiceCall,
                        IsSuccess = false,
                    }.ToJson(),
                }.ToJson();
            }
        }

        #region private methods

        private bool OperationNotSupported(Core.Business.Enums.HttpMethodType messageType, string uri)
        {
            if (messageType == Core.Business.Enums.HttpMethodType.Post)
                return false;

            _logger.LogWarning($"OperationNotSupported- messageType : {messageType} - uri :{uri}");
            return true;
        }

        private async Task<(bool isValid, object result)> ValidateResponseAndExtract(object taskResult)
        {
            dynamic task = taskResult as Task;
            if (task == null)
                return (false, null);

            var genericTypeArgs = taskResult.GetType().GenericTypeArguments;
            if (genericTypeArgs.Count() == 0)
                return (false, null);

            return (true, await task);
        }


        private (bool isValid, object objectToProcess, MethodInfo methodInfo, Type type) ValidateMessageAndExtract(DispatcherMessageHttpReq message)
        {
            var urlParts = message.EndPointModel.EndPointUri.Split("/");
            if (urlParts.Length <= 1)
                return (false, null, null, null);

            var actionPart = urlParts[urlParts.Length - 1];
            var controllerPart = urlParts[urlParts.Length - 2];

            var ControllerInfo = _controllerContainer.Get(controllerPart, actionPart);

            if (ControllerInfo.MethodInfo == null)
                return (false, null, null, null);

            var inputParameters = ControllerInfo.MethodInfo.GetParameters();
            if (inputParameters.Length == 0)
                return (false, null, null, null);

            var objectToProcess = JsonConvert.DeserializeObject(message.BodyBytes.ConvertToString(), ControllerInfo.InputType);

            if (actionPart == "GeneralReverse")
            {
                var command = (ReverseTransactionCommand)objectToProcess;
                if (message.RequestHeaders.TryGetValue("RequestId", out var allRequestIds))
                    command.RequestId = allRequestIds.Last();

                if (message.RequestHeaders.TryGetValue("accessToken", out var tokenHeader))
                    command.Token = tokenHeader.FirstOrDefault();
            }

            return (true, objectToProcess, ControllerInfo.MethodInfo, ControllerInfo.ControllerType);

        }

        private string GetFailedResponse(string requestId, string message)
        {
            _logger.LogWarning($"bts : ReqId : {requestId} - content : {message}");

            return new ResponseMessage
            {
                HttpStatusCode = (int)HttpStatusCode.BadRequest,
                IsSuccessStatusCode = false,
                RequestId = requestId,
                Content = new
                {
                    RsCode = 0,
                    Message = message,
                    IsSuccess = false,
                }.ToJson(),
            }.ToJson();
        }

    #endregion

}
}