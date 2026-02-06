using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.SecurityInfo.Models.SubModels
{
    public class Data
    {
        [JsonProperty("outParam")]
        public string OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
