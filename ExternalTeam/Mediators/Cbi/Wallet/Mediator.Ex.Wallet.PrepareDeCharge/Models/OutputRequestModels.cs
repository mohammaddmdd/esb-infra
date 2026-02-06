using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models
{
    public class OutputRequest
    {
        [JsonProperty("refNo")]
        public string RefNo { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                RefNo = inputRequest.RefNo,
            };
        }
    }
}
