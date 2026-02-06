using System.ComponentModel;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.GetTransactionBySpecialNumber
{
    public class ViewDepositTransactionsRequest 
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره سپرده")]
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("از تاریخ")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("تا تاریخ")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        [Description("شماره سریال")]
        public string TransferMoneyBillNumber { get; set; }

    }
}
