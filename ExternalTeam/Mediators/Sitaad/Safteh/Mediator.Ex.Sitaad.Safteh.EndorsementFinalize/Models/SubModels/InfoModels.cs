using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
// Note: Adapted to match the OpenAPI spec for Promissory Endorsement Finalize. The code search result for Info is for a different API.