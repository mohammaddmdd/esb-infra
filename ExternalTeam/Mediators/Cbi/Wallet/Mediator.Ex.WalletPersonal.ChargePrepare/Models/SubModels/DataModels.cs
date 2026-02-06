using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.ChargePrepare.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
