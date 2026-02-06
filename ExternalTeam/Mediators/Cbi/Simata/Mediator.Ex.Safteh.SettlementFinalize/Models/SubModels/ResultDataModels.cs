using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SettlementFinalize.Models.SubModels
{
    public class ResultData
    {
        [JsonProperty("MultiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        public static ResultData Create(Response response)
        {
            if (string.IsNullOrWhiteSpace(response?.Info?.MultiSignedPdf)) return null;

            return new ResultData
            {
                MultiSignedPdf = response.Info.MultiSignedPdf
            };
        }
    }
}
