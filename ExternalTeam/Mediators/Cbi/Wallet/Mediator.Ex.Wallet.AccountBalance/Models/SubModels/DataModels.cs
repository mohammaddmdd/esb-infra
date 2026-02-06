using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountBalance.Models.SubModels
{
    public class DataResponse
    {
        [JsonProperty("outParam")]
        public string OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
