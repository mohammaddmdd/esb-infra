using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models
{
    public class OutputRequest
    {
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        [JsonProperty("remainingAmount")]
        public string RemainingAmount { get; set; }

        public static OutputRequest Create(InputRequest input)
        {
            if (input == null) return null;
            return new OutputRequest
            {
                BankGuaranteeNo = input.BankGuaranteeNo,
                RemainingAmount = input.RemainingAmount.ToSafeString()
            };
        }
    }
}
