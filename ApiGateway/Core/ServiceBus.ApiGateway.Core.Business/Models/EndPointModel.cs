using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    [Serializable]
    public record EndPointModel
    {
        public EndPointModel()
        {
            QueryStrings = new Dictionary<string, string>();
            MethodName = "";
        }
        public int ModuleEndPointId { get; set; }
        public string EndPointUri { get; set; }
        public string MethodName { get; set; }
        public Dictionary<string, string> QueryStrings { get; set; }
        public Uri GetEndPointUri(ModuleType moduleType)
        {
            Uri uri = null;
      
            if (moduleType == ModuleType.Restful)
                uri = EndPointUri.Contains(".asmx") ? new Uri(EndPointUri.TrimEnd('/')) : new Uri((EndPointUri.Trim('/') + '/' + MethodName.Trim('/')).Trim('/'));
            else if (moduleType == ModuleType.Soap)
                uri = new Uri(EndPointUri.TrimEnd('/'));

            if (QueryStrings != null && QueryStrings.Any())
            {
                var sb = new StringBuilder();
                foreach (var item in QueryStrings)
                    sb.Append(item.Key + "=" + item.Value + "&");

                uri = new Uri((EndPointUri.Trim('/') + (EndPointUri.IndexOf("?") > 0 ? "&" : "?") + sb.ToString().Trim('&')).TrimStart('/'));
            }
            return uri;
        }

        public static EndPointModel Set(ModuleModel module, ModuleApi moduleApi, int endPointId)
        {

            var moduleEndpointUrl = module.ModuleEndPoints.FirstOrDefault(e => e.Id == endPointId)?.Url;

            if (string.IsNullOrEmpty(moduleEndpointUrl))
                throw ServiceBusServerException.EndpointUrlIsEmpty(module.Id);

            moduleEndpointUrl = moduleEndpointUrl.TrimEnd('/');

            return new EndPointModel { EndPointUri = moduleEndpointUrl.TrimEnd('/'), MethodName = moduleApi.ApiUrl.Trim('/') };
        }
    }
}
