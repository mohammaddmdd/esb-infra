using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Interface
{
    public interface IRedirectRequestHelper
    {
        byte[] GetEndPointRequestBody(byte[] requestBodyBytes, List<SoapModuleApiReplaceItemModel> soapModuleApiReplaceItems, string soapTargetNamespace, string methodName);
        MediaTypeHeaderValue GetEndPointRequestContentType(string requestContentType);
        string GetResponse(string endPointResponse, string methodName, List<string> listClassNames);
        HttpRequestMessage CreateHttpRequest(EndPointModel uri, string httpMethod, ModuleType moduleType);
    }
}
