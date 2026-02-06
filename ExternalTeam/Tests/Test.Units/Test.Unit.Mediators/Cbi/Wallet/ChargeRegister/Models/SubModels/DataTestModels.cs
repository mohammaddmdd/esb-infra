using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeRegister.Models.SubModels
{
    public class DataTest
    {
        [JsonProperty("resultSet")]
        public ResultSetTest ResultSet { get; set; }

        [JsonProperty("outParam")]
        public object OutParam { get; set; }
    }
}
