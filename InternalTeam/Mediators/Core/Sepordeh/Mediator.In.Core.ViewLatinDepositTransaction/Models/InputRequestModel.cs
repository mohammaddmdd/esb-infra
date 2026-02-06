using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.ViewLatinDepositTransaction.Models
{
    public interface IRequestModel { }
    public class InputRequestModel : IRequestModel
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
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountFrom { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AmountTo { get; set; }
        public string ShowDebtorTransactions { get; set; }
        public string ShowCreditorTransactions { get; set; }
        public int TransactionCount { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string FromTime { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string ToTime { get; set; }


    }
}

