using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels
{
    public class ResultData
    {
        public bool? ResultInquiry { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorCode { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorMessage { get; set; }

        public static ResultData Create(Data response)
        {
            if (response?.ResultValue is null)
                return null;

            return new ResultData()
            {
                ResultInquiry = response.ResultValue.GetValueOrDefault(),
                ErrorCode = response.ErrorCode,
                ErrorMessage = response.ErrorMessage
            };
        }
    }   
}
