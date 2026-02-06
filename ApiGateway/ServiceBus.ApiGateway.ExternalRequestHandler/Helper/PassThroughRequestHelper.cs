using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Helper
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
                throw new Exception();
            //    throw ServiceBusClientException.RequestContentTypeIsNotValid(requestContentType);
        }

        public string GetResponse(string endPointResponse, string outputTag, List<string> listClassNames)
        {
            return endPointResponse;
        }

        public HttpRequestMessage CreateHttpRequest(EndPointModel endPointModel, string httpMethod, ModuleType moduleType)
        {
            var uri = endPointModel.GetEndPointUri(moduleType);
            var httpRequest = new HttpRequestMessage
            {
                Method = new HttpMethod(httpMethod),
                RequestUri = uri
            };

            return httpRequest;
        }
    }
}
