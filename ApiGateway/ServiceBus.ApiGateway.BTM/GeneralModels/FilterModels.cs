using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.GeneralModels
{

    public class BaseFilter
    {
        [JsonProperty(Required = Required.Always)]
        public string TransactionId { get; set; }
    }
    public class FilterInquiryAccountTran
    {

    }
    public class PayaTransactionFilter
    {
        public string RequestId { get; set; }
        public List<string> TrackingNumbers { get; set; }
        public List<string> SourceIbans { get; set; }
        public List<string> EndToEndIds { get; set; }
        public List<string> ReferenceNumbers { get; set; }
        public List<string> DestinationIbans { get; set; }
        public string FromAmount { get; set; }
        public string ToAmount { get; set; }
        public DateTime? FromRegistrationDate { get; set; }
        public DateTime? ToRegistrationDate { get; set; }
        public DateTime? FromTransferDate { get; set; }
        public DateTime? ToTransferDate { get; set; }
        public string TransferType { get; set; }

    }
    public class TransferCardFilter
    {
        public string RequestId { get; set; }
        public string TransactionId { get; set; }
        public string ApprovalCode { get; set; }
        public bool CheckSuccessStatus { get; set; }
        public List<int> TransactionTypes { get; set; } = new List<int>();
    }
}
