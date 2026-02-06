using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("requestNo")]
        public string RequestNo { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                RequestNo = inputRequest.RequestNo,
            };
        }
    }
}
