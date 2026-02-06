using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.PurchasePrepare.Models.SubModels
{
    public class Data
    {
        ////[JsonProperty("outParam")]
        //public object OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
