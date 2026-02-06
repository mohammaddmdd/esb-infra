using Newtonsoft.Json;

namespace Mediator.Ex.Wallet.TransferPrepare.Models.SubModels
{
    public class DataResponse
    {
        //[JsonProperty("outParam")]
        //public object OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
