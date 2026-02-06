using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models.SubModels
{
    public class ResultData
    {
        public InnerResult Result { get; set; }

        public long? ErrorCode { get; set; }

        public bool? IsSuccess { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string ErrorMessage { get; set; }

        public static ResultData Set(Data data)
        {
            if (data == null) return null;

            return new ResultData
            {
                IsSuccess = data.IsSuccess,
                ErrorCode = data.ErrorCode,
                ErrorMessage = data.ErrorMessage,
                Result = InnerResult.Create(data.Result),
            };
        }
    }
}
