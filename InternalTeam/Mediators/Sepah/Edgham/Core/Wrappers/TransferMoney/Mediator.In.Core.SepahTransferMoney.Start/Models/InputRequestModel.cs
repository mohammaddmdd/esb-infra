using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.SepahTransferMoney.Start.Models
{
    public class InputRequestModel : CoreEdghamRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")] 
        public string DestinationDepositNumber { get; set; }
        public string DocumentSerialNumber { get; set; }
        public long Amount { get; set; }
        public string TransferMoneyBillNumber { get; set; }
        public string BankName { get; set; }
        public string IpAdresess { get; set; }
        public string BranchCode { get; set; }
        public string ItemComment { get; set; }
        public string UserName { get; set; }
        public List<Detail> SrcSystemMetaData { get; set; }
        public List<Detail> DstSystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}

