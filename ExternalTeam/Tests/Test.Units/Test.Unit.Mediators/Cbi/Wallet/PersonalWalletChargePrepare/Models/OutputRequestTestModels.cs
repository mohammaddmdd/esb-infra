using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("refNo")]
        public string RefNo { get; set; }

        internal static OutputRequestTest Create(InputRequestTest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequestTest
            {
                RefNo = inputRequest.RefNo,
            };
        }
    }
}
