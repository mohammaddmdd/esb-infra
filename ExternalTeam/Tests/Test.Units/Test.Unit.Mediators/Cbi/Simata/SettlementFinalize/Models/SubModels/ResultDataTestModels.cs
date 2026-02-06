using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models.SubModels
{
    public class ResultDataTest
    {
        [JsonProperty("MultiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        public static ResultDataTest Create(ResponseTest response)
        {
            if (response.Info == null) return null;

            return new ResultDataTest
            {
                MultiSignedPdf = response.Info?.MultiSignedPdf
            };
        }
    }
}
