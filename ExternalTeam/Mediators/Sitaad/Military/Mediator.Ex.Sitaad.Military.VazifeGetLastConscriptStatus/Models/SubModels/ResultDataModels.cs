using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models.SubModels
{
    public class ResultData
    {
        public string Description { get; set; }

        public string Result { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ExpirationDate { get; set; }

        public static ResultData Create(Data data)
        {
            if (data is null)
                return null;

            return new ResultData
            {
                Description = data.Description,
                Result = data.Result,
                ExpirationDate = !string.IsNullOrWhiteSpace(data.ExpirationDate) ? data.ExpirationDate : null ,
            };
        }
    }
}
