using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.PersonalWalletChargePrepare.Models.SubModels
{
    public class DataTest
    {
        [JsonProperty("resultset")]
        public ResultSetTest ResultSet { get; set; }
    }
}
