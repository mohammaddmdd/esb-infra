using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.RegisterFailedInstallment.Models
{
    public class OutputRequest
    {
        [JsonProperty("referenceId")]
        public decimal ReferenceId { get; set; }

        [JsonProperty("controlCode")]
        public string ControlCode { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("trDate")]
        public string TrDate { get; set; }

        [JsonProperty("trTime")]
        public string TrTime { get; set; }        

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("gatewayTypeCode")]
        public string GatewayTypeCode { get; set; }

        [JsonProperty("errorCode")]
        public decimal ErrorCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Amount = inputRequest.Amount,
                BankCode = inputRequest.BankCode,
                ControlCode = inputRequest.ControlCode,
                GatewayTypeCode = inputRequest.GatewayTypeCode,
                ReferenceId = inputRequest.ReferenceId,
                ErrorCode = inputRequest.ErrorCode,
                TrDate = inputRequest.TrDate,
                TrTime = inputRequest.TrTime
            };
        }
    }
}
