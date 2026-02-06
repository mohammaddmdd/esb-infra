using Newtonsoft.Json;
using System;

namespace Mediator.Ex.Sitaad.Safteh.GradualRequest.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnSignedPdf { get; set; }

        public string RequestId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ClientName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestType { get; set; }

        public static ResultData CreateSuccess(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                ClientName = null,
                UnSignedPdf = info.UnSignedPdf,
                RequestId = info.RequestId,
                RequestType = null,
            };
        }
        public static ResultData CreateUnsuccess(Info info)
        {
            if (info is null)
                return null;

            return new ResultData
            {
                ClientName = info.ClientName,
                UnSignedPdf = null,
                RequestId = info.RequestId,
                RequestType = info.RequestType,
            };
        }
    }
}
