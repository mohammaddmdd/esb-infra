using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Exceptions;
using ServiceBus.ApiGateway.Core.Infra.Exception.Core.Models;
using System.Collections.Generic;
using System.Net;

namespace ServiceBus.ApiGateway.Core.Business.Exceptions
{
    public class ServiceBusClientException : ClientException
    {
        protected ServiceBusClientException(string errorCode, string logMessage, string userMessage, string userMessageName, HttpStatusCode statusCode = HttpStatusCode.BadRequest)
            : base(new ExceptionMessage("SBC_" + errorCode, logMessage, userMessage, userMessageName), statusCode)
        {
        }

        public static System.Exception RequestItemNotFound(int requestItemId) =>
            new ServiceBusClientException("1", $"RequestItem with Id ({requestItemId}) not found.", ErrorMessages.NotFoundRequest, "NotFoundRequest", HttpStatusCode.NotFound);
        public static System.Exception RequestItemNotFound(int requestId, int index) =>
            new ServiceBusClientException("2", $"RequestItem with RequestId ({requestId}) and Index ({index}) not found.", ErrorMessages.NotFoundRequest, "NotFoundRequest", HttpStatusCode.NotFound);
        public static ServiceBusClientException NoSubscription(int clientId, string absolutePath) =>
            new ServiceBusClientException("3", $"No Subscription has been found for ClientId ({clientId}) and absolutePath ({absolutePath})", ErrorMessages.NotExistedPermission, "NotExistedPermission", HttpStatusCode.NotFound);

        public static ServiceBusClientException NoSubscriptionApiFound(int subscriptionId, string absolutePath) =>
           new ServiceBusClientException("4", $"No SubscriptionApi has been found for SubscriptionId ({subscriptionId}) and absolutePath ({absolutePath})", ErrorMessages.NotExistedPermission, "NotExistedPermission", HttpStatusCode.Unauthorized);
        public static ServiceBusClientException IpIsNotInRange(string clientIP) =>
            new ServiceBusClientException("5", $"Request IP ({clientIP}) is not valid ", ErrorMessages.NotExistedPermission, "NotExistedPermission", HttpStatusCode.Unauthorized);
        public static ServiceBusClientException MaximumRequestReached(int subscriptionApiId) =>
            new ServiceBusClientException("6", $"Maximum Request Reached for SubscriptionApiId ({subscriptionApiId})", ErrorMessages.NotExistedPermission, "NotExistedPermission", HttpStatusCode.Forbidden);
        public static ServiceBusClientException InvalidSwaggerHttpMethod(string httpMethod) =>
            new ServiceBusClientException("7", $"Invalid Swagger HttpMethod ({httpMethod})", ErrorMessages.InvalidRequest, "InvalidRequest");
        public static ServiceBusClientException ModuleNotFound(string moduleSection) =>
            new ServiceBusClientException("8", $"Module not found For ModuleSection:{moduleSection}", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.NotFound);
		public static ServiceBusClientException RequestContentTypeIsNotValid(string contentType) =>
            new ServiceBusClientException("9", $"RequestContentType:'{contentType}' is not valid", ErrorMessages.InvalidContentType, "InvalidContentType");
        public static ServiceBusClientException NoApiKeyHeader =>
            new ServiceBusClientException("10", $"NoApiKeyHeader", ErrorMessages.UnauthorizedRequest, "UnauthorizedRequest");
        public static ServiceBusClientException NotFoundActiveClient(string apikey) =>
            new ServiceBusClientException("11", $"Active Client for apikey ({apikey}) not found", ErrorMessages.NotFoundActiveClient, "NotFoundActiveClient", HttpStatusCode.Forbidden);
        public static ServiceBusClientException AuthenticationFailed =>
            new ServiceBusClientException("12", $"AuthFailed", ErrorMessages.AuthenticationFailed, "AuthenticationFailed", HttpStatusCode.Unauthorized);
        public static ServiceBusClientException ModuleApiNotFound(string url) =>
            new ServiceBusClientException("13", $"Not found ModuleApi for url({url.RemoveQueryStringKeys()})", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.NotFound);
        public static ServiceBusClientException PortIsNotValid(int moduleApiId, int? serverPort, int configedPort) =>
            new ServiceBusClientException("14", $"Access to the ModuleApiId:({moduleApiId}) is not possible through Port:({serverPort}),configedPort:({configedPort})", ErrorMessages.NotExistedPermission, "NotExistedPermission", HttpStatusCode.Forbidden);
        public static ServiceBusClientException AsyncRequestNotSupported() =>
            new ServiceBusClientException("15", $"Async request is not supported", ErrorMessages.AsyncRequestNotSupported, "AsyncRequestNotSupported");
        public static ServiceBusClientException AsyncInquiryRequestNotSupported() =>
            new ServiceBusClientException("15", $"AsyncInquiry request is not supported", ErrorMessages.AsyncInquiryRequestNotSupported, "AsyncInquiryRequestNotSupported");
        public static ServiceBusClientException HttpResponseMessageTimeOut() =>
         new ServiceBusClientException("16", "HttpResponseMsgTimeOut", ErrorMessages.RequestTimeout, "RequestTimeout", HttpStatusCode.RequestTimeout);
        public static ServiceBusClientException SoapActionNotFound() =>
            new ServiceBusClientException("17", "SoapActionNotFound", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.BadRequest);
        public static ServiceBusClientException ModuleApiNotMatch(int clientId, List<string> scopes) =>
            new ServiceBusClientException("18", $"No moduleApi matched for ClientId ({clientId}) and scopes ({string.Join(",", scopes)})", ErrorMessages.NotExistedPermission, "NotExistedPermissionForScope", HttpStatusCode.Unauthorized);
        public static ServiceBusClientException SignOprationFailed(string exception) =>
            new ServiceBusClientException("19", $"Error in Sign with Rsa thrown: {exception}", ErrorMessages.DecryptionError, "SignatureCreationError", HttpStatusCode.InternalServerError);
        public static ServiceBusClientException HeadersIsNull() =>
            new ServiceBusClientException("20", "HeadersIsNull", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.BadRequest);
        public static ServiceBusClientException ErrorInSettings(string exception) =>
         new ServiceBusClientException("21", $"Error In Settings: {exception}", ErrorMessages.ErrorInSettings, "ErrorInSettings", HttpStatusCode.BadRequest);

        public static ServiceBusClientException ClientNotInValidRangeIp(string ipAddress) =>
           new ServiceBusClientException("22", $"Client Not In Valid RangeIp: {ipAddress}", ErrorMessages.ClientNotInValidRangeIp, "InvalidIpAddress", HttpStatusCode.Forbidden);

		public static ServiceBusClientException ClientIpDateTimeForbidden(string ipAddress, DateTime? from, DateTime? until) =>
		  new ServiceBusClientException("22", $"Client with the ip: {ipAddress} is not allowed access now. Valid date range is from {from} until {until}", ErrorMessages.ClientNotInValidRangeIp, "ClientNotInValidRangeIp", HttpStatusCode.Forbidden);

		public static ServiceBusClientException ErrorInSystemRequirements(string address) =>
           new ServiceBusClientException("0", $"Error In System Requirements: Redis is not available on address {address}", "به علت بروز مشکل عملیات شما انجام نشد", "ErrorInSystemRequirements", HttpStatusCode.InternalServerError);

		public static ServiceBusClientException ActiveModuleOrModuleApiNotFound(string moduleSection) =>
			new ServiceBusClientException("23", $"Active Module or ModuleApi not found For ModuleSection:{moduleSection}", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.NotFound);

		public static ServiceBusClientException HttpMethodInModuleApiAndRequestNotMatch(string moduleApiHttpMethod, string requestHttpMethod) =>
			new ServiceBusClientException("24", $"HttpMethod In ModuleApi: {moduleApiHttpMethod} And HttpMethod in Request :{requestHttpMethod} NotMatch", ErrorMessages.InvalidRequest, "InvalidRequest", HttpStatusCode.Forbidden);


	}
}