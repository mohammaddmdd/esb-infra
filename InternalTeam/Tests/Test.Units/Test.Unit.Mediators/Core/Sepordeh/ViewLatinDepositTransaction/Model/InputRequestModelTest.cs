using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Sepordeh.ViewLatinDepositTransaction.Model
{
    public class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencyIsoCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1207")]
        public string FromDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "pdatetime(yyyy/MM/dd)=>1207")]
        public string ToDate { get; set; }
        public string AmountFrom { get; set; }
        public string AmountTo { get; set; }
        public string ShowDebtorTransactions { get; set; }
        public string ShowCreditorTransactions { get; set; }
        public string TransactionCount { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string FromTime { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string ToTime { get; set; }

    }
}
