// OutputRequest.cs
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models
{
    public class OutputRequest
    {
        [JsonProperty("remainingAmount")]
        public string RemainingAmount { get; set; }

        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                RemainingAmount = input.RemainingAmount.ToSafeString(),
                BankGuaranteeNo = input.BankGuaranteeNo,
            };
        }
    }
}
