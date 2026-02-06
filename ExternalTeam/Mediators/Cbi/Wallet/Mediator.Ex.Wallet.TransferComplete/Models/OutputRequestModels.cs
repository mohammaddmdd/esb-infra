using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferComplete.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            return new OutputRequest
            {
                RequestNo = inputRequest.RequestNo,
            };
        }
    }
}
