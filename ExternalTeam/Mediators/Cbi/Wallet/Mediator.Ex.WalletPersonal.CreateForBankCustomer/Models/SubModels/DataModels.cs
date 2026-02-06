
using Newtonsoft.Json;

namespace Mediator.Ex.WalletPersonal.CreateForBankCustomer.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resultSet")]
        public ResultSet ResultSet { get; set; }
    }
}
