using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.InstallmentStatusInquiry.Models.SubModels
{
    public class ResultData
    {
        public decimal? ReferenceId { get; set; }

        public string ControlCode { get; set; }

        public string Amount { get; set; }

        public string TrDate { get; set; }

        public string TrTime { get; set; }

        public string Rrn { get; set; }

        public string BankCode { get; set; }

        public string GatewayTypeCode { get; set; }

        public decimal? ErrorCode { get; set; }

        public static ResultData Set(Response response)
        {
            if (response?.ResultData is null)
                return null;

            return new ResultData
            {
                Amount = response.ResultData.Amount,
                ReferenceId = response.ResultData.ReferenceId,
                BankCode = response.ResultData.BankCode,
                ControlCode = response.ResultData.ControlCode,
                ErrorCode = response.ResultData.ErrorCode,
                GatewayTypeCode = response.ResultData.GatewayTypeCode,
                Rrn = response.ResultData.Rrn,
                TrDate = response.ResultData.TrDate,
                TrTime = response.ResultData.TrTime
            };
        }
    }

    public class ResponseResultData
    {
        [JsonProperty("referenceId")]
        public decimal? ReferenceId { get; set; }

        [JsonProperty("controlCode")]
        public string ControlCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("trDate")]
        public string TrDate { get; set; }

        [JsonProperty("trTime")]
        public string TrTime { get; set; }

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("gatewayTypeCode")]
        public string GatewayTypeCode { get; set; }

        [JsonProperty("errorCode")]
        public decimal? ErrorCode { get; set; }
    }
}
