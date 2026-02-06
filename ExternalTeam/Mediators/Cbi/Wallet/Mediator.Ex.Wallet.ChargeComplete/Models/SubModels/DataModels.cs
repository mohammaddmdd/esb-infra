using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class Data
    {
        [JsonProperty("outParam")]
        public object OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResponseResultSet ResultSet { get; set; }
    }
}
