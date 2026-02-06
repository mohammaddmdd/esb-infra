using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;

namespace ServiceBus.ApiGateway.Business.Helper
{
    public class PassThroughRequestHelper : IRedirectRequestHelper
    {
        public byte[] GetEndPointRequestBody(byte[] requestBodyBytes, List<SoapModuleApiReplaceItemModel> soapModuleApiReplaceItems, string soapTargetNamespace, string methodName)
        {
            return requestBodyBytes;
        }

        public MediaTypeHeaderValue GetEndPointRequestContentType(string requestContentType)
        {
            if (string.IsNullOrEmpty(requestContentType)) return null;
            if (MediaTypeWithQualityHeaderValue.TryParse(requestContentType, out var mediaType))
                return mediaType;
            else
                throw ServiceBusClientException.RequestContentTypeIsNotValid(requestContentType);
        }

        public string GetResponse(string endPointResponse, string outputTag, List<string> listClassNames)
        {
            return endPointResponse;
        }

        public HttpRequestMessage CreateHttpRequest(EndPointModel endPointModel, string httpMethod, ModuleType moduleType)
        {
            var uri = endPointModel.GetEndPointUri(moduleType);
            HttpRequestMessage httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod(httpMethod),
                RequestUri = uri
            };

            return httpRequest;
        }
    }
}
