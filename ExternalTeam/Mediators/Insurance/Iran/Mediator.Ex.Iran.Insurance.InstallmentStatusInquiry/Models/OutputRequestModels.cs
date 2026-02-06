using Newtonsoft.Json;

namespace Mediator.Ex.Iran.Insurance.InstallmentStatusInquiry.Models
{
    public class OutputRequest
    {
        [JsonProperty("referenceId")]
        public decimal ReferenceId { get; set; }

        [JsonProperty("controlCode")]
        public string ControlCode { get; set; }

        [JsonProperty("bankCode")]
        public string BankCode { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string bankCode)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                ReferenceId = inputRequest.ReferenceId,
                ControlCode = inputRequest.ControlCode,
                BankCode = bankCode
            };
        }
    }
}
