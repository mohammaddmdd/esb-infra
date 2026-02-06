using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryDocumentFetch.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }

        public static ResultData Create(Info info)
        {
            if (info == null) return null;
            return new ResultData
            {
                MultiSignedPdf = info.MultiSignedPdf,
                Count = info.Count
            };
        }
    }

   
}
