using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferPrepare.Models
{
    public class OutputRequest
    {
        [JsonProperty("refNo")]
        public string RefNo { get; set; }
        public static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;
            return new OutputRequest
            {
                RefNo = inputRequest.RefNo
            };

        }
    }
}
