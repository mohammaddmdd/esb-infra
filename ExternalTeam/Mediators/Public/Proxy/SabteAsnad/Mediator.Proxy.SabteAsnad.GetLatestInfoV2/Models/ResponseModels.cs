using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;
using Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models.SubModels;

namespace Mediator.Proxy.SabteAsnad.GetLatestInfoV2.Models
{
    public class SitaadResponse
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }


}
