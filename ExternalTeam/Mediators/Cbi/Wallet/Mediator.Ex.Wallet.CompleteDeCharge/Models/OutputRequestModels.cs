using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.CompleteDeCharge.Models
{
    public class OutputRequest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        public static OutputRequest Set(InputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest()
            {
                RequestNo = inputRequest.RequestNo
            };
        }
    }
}
