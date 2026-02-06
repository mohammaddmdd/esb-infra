using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class DataResultResponse
    {
        [JsonProperty("Successful")]
        public bool? Successful { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("No")]
        public string Number { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }

        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("serviceStatus")]
        public List<ServiceStatus> ServiceStatus { get; set; }

    }

    public class DataResult
    {
        public bool? Successful { get; set; }

        public string Message { get; set; }

        public string Number { get; set; }

        public string Description { get; set; }

        public string Code { get; set; }

        public static DataResult Set(DataResultResponse data)
        {
            if (data is null)
                return null;

            return new DataResult
            {
                Successful = data.Successful,   
                Message = data.Message,
                Number = data.Number,
                Description = data.Description,
                Code = data.Code,   
            };
        }
    }
}
