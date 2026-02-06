using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models.SubModels
{
    public class DataTest
    {
        [JsonProperty("outParam")]
        public string OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResponseResultSetTest ResultSet { get; set; }
    }
}
