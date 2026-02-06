using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models.SubModels
{
    public class InnerResultResponse
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("updateDate")]
        public string UpdateDate { get; set; }

    }

    public class InnerResult
    {
        public string NationalCode { get; set; }

        public string UpdateDate { get; set; }

        public static InnerResult Create(InnerResultResponse response)
        {
            if(response is null)
                return null;

            return new InnerResult
            {
                NationalCode = response.NationalCode,
                UpdateDate = response.UpdateDate
            };
        }
    }
}
