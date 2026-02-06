using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Chakad.ChequeTransfer.Models
{
    public class TransferTest
    {
        [JsonProperty("sayadId")]
        public string SayadId { get; set; }

        [JsonProperty("holder")]
        public HolderTest Holder { get; set; }

        [JsonProperty("receivers")]
        public List<ReceiverTest> Receivers { get; set; }


        [JsonProperty("signers")]
        public List<ChequeSignerTest> Signers { get; set; }


        [JsonProperty("acceptTransfer")]
        public int AcceptTransfer { get; set; }


        [JsonProperty("description")]
        public string Description { get; set; }


        [JsonProperty("giveBack")]
        public int? GiveBack { get; set; }


        [JsonProperty("reason")]
        public string Reason { get; set; }


        [JsonProperty("toIban")]
        public string ToIban { get; set; }
    }
}