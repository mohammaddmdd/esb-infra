using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Net.Http;
using System.Net.Http.Headers;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Helper
{
    public interface IRedirectRequestHelper
    {
        byte[] GetEndPointRequestBody(byte[] requestBodyBytes, List<SoapModuleApiReplaceItemModel> soapModuleApiReplaceItems, string soapTargetNamespace, string methodName);
        MediaTypeHeaderValue GetEndPointRequestContentType(string requestContentType);
        string GetResponse(string endPointResponse, string methodName, List<string> listClassNames);
        HttpRequestMessage CreateHttpRequest(EndPointModel uri, string httpMethod, ModuleType moduleType);
    }
}
