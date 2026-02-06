using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnSignedPdf { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ClientName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestType { get; set; }

        public static ResultData CreateSuccess(Info info)
        {
            if (info == null) return null;
            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = info.UnSignedPdf,
                ClientName = null,
                RequestType = null
            };
        }
        public static ResultData CreateUnsuccess(Info info)
        {
            if (info == null) return null;
            return new ResultData
            {
                RequestId = info.RequestId,
                UnSignedPdf = null,
                ClientName = info.ClientName,
                RequestType = info.requestType
            };
        }
    }
}