using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models
{
    public class OutputRequest
    {
        [JsonProperty("refNo")]
        public string RefNo { get; set; }       

        internal static OutputRequest Create(InputRequest inputRequest)
        {
            if (inputRequest == null) return null;

            return new OutputRequest
            {
                RefNo = inputRequest.RefNo,                
            };
        }
    }
}
