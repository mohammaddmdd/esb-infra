using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.RegisterInstallment.Models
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

        [JsonProperty("rrn")]
        public string Rrn { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        [JsonProperty("gatewayTypeCode")]
        public string GatewayTypeCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Rrn = inputRequest.Rrn,
                Amount = inputRequest.Amount,
                TrDate = inputRequest.TrDate,
                TrTime = inputRequest.TrTime,             
                BankCode = inputRequest.BankCode,
                ControlCode = inputRequest.ControlCode,
                GatewayTypeCode = inputRequest.GatewayTypeCode,
                ReferenceId = inputRequest.ReferenceId           
            };
        }
    }
}
