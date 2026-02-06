using System.Net;
using System.Resources;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class ServiceBusServerException : ServerException
    {
        protected ServiceBusServerException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError)
            : base(new ExceptionMessage("SBS_" + errorCode, logMessage, userMessage, userMessageName), httpStatusCode)
        {
        }

        public static ServiceBusServerException NoModuleEndpoint(int subscriptionId, int moduleId) =>
            new ServiceBusServerException("1",
                $"No api endpoint is added for SubscriptionId ({subscriptionId}) and ModuleId ({moduleId})",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException EndpointUrlIsEmpty(int moduleId) =>
            new ServiceBusServerException("2", $"All ModuleEndPoint Url for moduleId ({moduleId}) is empty",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException ClaimNotFound(string claimKey) =>
            new ServiceBusServerException("3", $"Claim ({claimKey}) Not Found.", ErrorMessages.InvalidRequest, "InvalidRequest");

        public static ServiceBusServerException InvalidMethodType(string methodType) =>
            new ServiceBusServerException("4", $"Invalid MethodType ({methodType})", ErrorMessages.InvalidRequest, "InvalidRequest");

        public static ServiceBusServerException NotFoundModuleEndpointType(string moduleEndpointType) =>
            new ServiceBusServerException("5", $"Not found ModuleEndpointType ({moduleEndpointType})",
                string.Format(ErrorMessages.NotFoundApiEndpointType, moduleEndpointType), "NotFoundApiEndpointType");

        public static ServiceBusServerException NotFoundRulePeriodType(string rulePeriodType) =>
            new ServiceBusServerException("6", $"Not found RulePeriodTyp ({rulePeriodType})",
                string.Format(ErrorMessages.NotFoundRulePeriodType, rulePeriodType), "NotFoundRulePeriodType");

        public static ServiceBusServerException Timeout(string request) =>
            new ServiceBusServerException("7", $"Request ({request}) was timed out", ErrorMessages.RequestTimeout, "RequestTimeout");


        public static ServiceBusServerException EndPointSendException(string message) =>
            new ServiceBusServerException("8", $"EndPoint send exception.ExceptionMessage:{message}",
                ErrorMessages.ErrorInCallingService, "ErrorInCallingService");

        public static ServiceBusServerException ContentEncodingException(string contentEncoding) =>
            new ServiceBusServerException("9",
                $"Exception in ContentEncoding implement.ContentEncoding:{contentEncoding}",
                ErrorMessages.ContentEncodingError, "ContentEncodingError");

        public static ServiceBusServerException AcceptEncodingException(string acceptEncoding) =>
            new ServiceBusServerException("10",
                $"Exception in AcceptEncoding implement.AcceptEncoding:{acceptEncoding}",
                ErrorMessages.AcceptEncodingError, "AcceptEncodingError");

        public static ServiceBusServerException SoapActionIsEmpty(string methodName) =>
            new ServiceBusServerException("11", $"SoapAction for MethodName ({methodName}) is empty",
                ErrorMessages.ErrorInCallingService, "ErrorInCallingService");

        public static ServiceBusServerException ActiveMqIsNotConnected() =>
            new ServiceBusServerException("12", $"AMQ is Disable Check AppSetting", ErrorMessages.ErrorInSettings, "UnknownError");

        public static ServiceBusServerException NotFoundModuleEndpoint(int moduleId) =>
            new ServiceBusServerException("13", $"Not found ModuleEndpoint for ModuleId:({moduleId})",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException NotConfigedFlagPrivateKeyPath() =>
            new ServiceBusServerException("14", "Not configed PrivateKeyPath for Flag", ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException SoapActionIsEmpty() =>
            new ServiceBusServerException("15", $"SoapAction is empty", ErrorMessages.ErrorInCallingService, "ErrorInCallingService");

        public static ServiceBusServerException ErrorInEncryptionResponseBody() =>
            new ServiceBusServerException("16", "Encryption for empty response body is invalid",
                ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException EndpointReturnedHttpResponse() =>
           new ServiceBusServerException("17", "Endpoint response format is http and invalid",
               ErrorMessages.EndpointResponseIsHttp, "UnknownError");

        public static ServiceBusServerException ErrorInHttpRequestMessage() =>
          new ServiceBusServerException("18", "Http Request Message Not Create",
              ErrorMessages.ErrorInHttpRequestMessage, "ErrorInCallingService", HttpStatusCode.BadRequest);

        public static ServiceBusServerException ErrorInHttpResponseMessage(HttpStatusCode statusCode) =>
          new ServiceBusServerException("19", "Error In Http Response Message",
              ErrorMessages.ErrorInHttpResponseMessage, "ErrorInCallingService", statusCode);

        public static ServiceBusServerException ErrorInMappingInputs() =>
          new ServiceBusServerException("20", "Error In Mapping Inputs",
              ErrorMessages.ErrorInSettings, "ErrorInMappingInputs");

        public static ServiceBusServerException ErrorInCacheValidResponse(string exception) =>
         new ServiceBusServerException("21", $"Error In Cache Valid Response: {exception}",
             ErrorMessages.ErrorInSettings, "ErrorInCacheValidResponse");

        public static ServiceBusServerException NotFoundModuleApiCacheItems(int moduleApiId) =>
          new ServiceBusServerException("22", $"Not found ModuleApiCacheItem for ModuleApiId:({moduleApiId})",
              ErrorMessages.ErrorInSettings, "ErrorInSettings");

        public static ServiceBusServerException ServiceUnavailable(string serviceAddress) =>
          new ServiceBusServerException("23", $"Service Unavailable Url:({serviceAddress})",
              ErrorMessages.ServiceIsUnavailable, "ServiceIsUnavailable");

        public static ServiceBusServerException NotConfigedProperlyCircuitBreakerFailingCodes() =>
            new ServiceBusServerException("24", "Not Configed Properly CircuitBreaker Failing Codes", ErrorMessages.ErrorInSettings, "ErrorInSettings");

    }
}