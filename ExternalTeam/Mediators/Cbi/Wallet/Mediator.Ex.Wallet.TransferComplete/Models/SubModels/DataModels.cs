using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferComplete.Models.SubModels
{
    public class Data
    {
        [JsonProperty("outParam")]
        public object OutParam { get; set; }

        [JsonProperty("resultSet")]
        public object ResultSet { get; set; }
    }
}
