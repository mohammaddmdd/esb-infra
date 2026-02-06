using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ResultData
    {
        public long ClientRowID { get; set; }

        public string PostCode { get; set; }

        [JsonProperty("Succ")]
        public bool IsSuccess { get; set; }

        public SubResult Result { get; set; }

        public string TraceId { get; set; }

        public static ResultData Set(ResponseData responseData)
        {
            if (responseData == null) return null;

            return new ResultData
            {
                ClientRowID = responseData.ClientRowID,
                PostCode = responseData.Postcode,
                IsSuccess = responseData.IsSuccess,
                TraceId = responseData.TraceId,
                Result = SubResult.Set(responseData.Result)
            };
        }
    }

    public class UnSuccessResultData
    {
        public string TraceId { get; set; }

        public static UnSuccessResultData Create(string traceId)
        {
            if (traceId == null) return null;

            return new UnSuccessResultData
            {
                TraceId = traceId,
            };
        }
    }
}
