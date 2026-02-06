using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.IssueDocumentForBourse.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int BrokerId { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }
       
        public bool? ShowDocumentNumber { get; set; }
        public string TransferBillNumber { get; set; }
      
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DocumentTitle { get; set; }
        public string TerminalCode { get; set; }
        public string TransactionChannel { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        public List<DocumentItem> DocumentItem { get; set; }
    }

    public class DocumentItem
    {
        public bool? IsDeptor
        {
            get { return IsDebtor; }
            set { if (value != null) IsDebtor = value; }
        }

        public bool? IsDebtor { get; set; }

        public string Personnelcode { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AccountNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Comment { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string ItemSOC { get; set; }
        public string IsoCode { get; set; }
        public string GateType { get; set; }
        public string TransactionFirstName { get; set; }
        public string TransactionLastName { get; set; }
        public string SrcDepositNumber { get; set; }
        public string DestDepositNumber { get; set; }
        public string SideName { get; set; }
        public string SequenceCounter { get; set; }
        public string RRN { get; set; }
        public string AcquireBankId { get; set; }
        public string AcquireBankCode { get; set; }
        public string AcquireBankName { get; set; }
        public string BillNumber { get; set; }
        public List<Detail> SystemMetaData { get; set; }
        public List<Detail> ItemUserMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
