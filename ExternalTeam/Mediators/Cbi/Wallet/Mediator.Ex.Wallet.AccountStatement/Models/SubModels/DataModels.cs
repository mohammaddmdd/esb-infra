using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.AccountStatement.Models.SubModels
{
    public class Data
    {
        [JsonProperty("outParam")]
        public string OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSetResponse ResultSet { get; set; }
    }
}
