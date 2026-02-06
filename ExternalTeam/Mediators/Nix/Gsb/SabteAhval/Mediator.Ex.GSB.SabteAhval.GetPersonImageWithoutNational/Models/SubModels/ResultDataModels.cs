using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetPersonImageWithoutNational.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Image { get; set; }

        public string TraceId { get; set; }

        public static ResultData Set(string image, string traceId = null)
        {
            if (string.IsNullOrWhiteSpace(image) && string.IsNullOrWhiteSpace(traceId))
                return null;

            return new ResultData
            {
                Image = image,
                TraceId = traceId
            };
        }
    }
}
