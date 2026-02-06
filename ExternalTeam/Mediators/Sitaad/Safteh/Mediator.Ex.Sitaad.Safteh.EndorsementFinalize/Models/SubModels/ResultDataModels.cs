using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Info info)
        {
            if (info is null) 
                return null;

            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf
            };
        }
    }
}
// Note: Adapted to match the OpenAPI spec for Promissory Endorsement Finalize. The code search result for ResultData is for a different API.