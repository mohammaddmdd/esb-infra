
using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.ChargeRegister.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }

        [JsonProperty("outParam")]
        public object OutParam { get; set; }
    }
}
