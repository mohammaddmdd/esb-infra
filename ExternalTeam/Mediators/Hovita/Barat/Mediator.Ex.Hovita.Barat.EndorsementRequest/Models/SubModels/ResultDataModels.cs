using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.EndorsementRequest.Models.SubModels
{
    public class ResultData
    {
        public string RequestId { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string UnSignedPdf { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EndorsementSerialnumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ClientName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string EnClientName { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string RequestType { get; set; }

        public static ResultData Create(Info response)
        {
            if (response is null)
                return null;

            return new ResultData
            {
                RequestId = response.RequestId,
                UnSignedPdf = response.UnSignedPdf,
                EndorsementSerialnumber = response.EndorsementSerialnumber,
                ClientName = response.ClientName,
                EnClientName = response.EnClientName,
                RequestType = response.RequestType,
            };
        }
    }
}
