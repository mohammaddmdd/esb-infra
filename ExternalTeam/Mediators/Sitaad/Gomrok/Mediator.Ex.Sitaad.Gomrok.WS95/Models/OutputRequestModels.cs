using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS95.Models
{
    public class OutputRequest
    {
        [JsonProperty("bankGuaranteeNo")]
        public string BankGuaranteeNo { get; set; }

        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                BankGuaranteeNo = inputRequest.BankGuaranteeNo
            };
        }
    }
}
