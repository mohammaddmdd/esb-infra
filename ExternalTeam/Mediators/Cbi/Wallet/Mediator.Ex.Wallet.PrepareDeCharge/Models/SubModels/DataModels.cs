using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PrepareDeCharge.Models.SubModels
{
    public class Data
    {
        ////[JsonProperty("outParam")]
        //public object OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
