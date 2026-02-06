using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.AccountBalance.Models.SubModels
{
    public class DataTest
    {
        [JsonProperty("outParam")]
        public string OutParam { get; set; }

        [JsonProperty("resultSet")]
        public ResultSetTest ResultSet { get; set; }
    }
    public class ResultSetTest
    {
        [JsonProperty("output")]
        public OutputResponseTest Output { get; set; }
    }
    public class OutputResponseTest
    {
        [JsonProperty("actualbalance")]
        public long? Actualbalance { get; set; }

        [JsonProperty("holdBalance")]
        public long? HoldBalance { get; set; }

        [JsonProperty("quarterBalance")]
        public long? QuarterBalance { get; set; }

        [JsonProperty("totalAmount")]
        public long? TotalAmount { get; set; }

        [JsonProperty("accountType")]
        public int? AccountType { get; set; }

        [JsonProperty("accountTitle")]
        public string AccountTitle { get; set; }

        [JsonProperty("accountNo")]
        public string AccountNo { get; set; }
    }
}
