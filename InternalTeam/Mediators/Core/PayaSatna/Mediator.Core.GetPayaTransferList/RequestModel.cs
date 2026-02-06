using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Core.GetPayaTransferList
{
    public class RequestModel
    {
        public int? FirstResult { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxResult { get; set; }

        public string FromDate { get; set; }

        public string ToDate { get; set; }

        public int? AmountFrom { get; set; }

        public int? AmountTo { get; set; }

        public string TransactionNumber { get; set; }

        public string DepositNumber { get; set; }

        public string Status { get; set; }
        public string DestinationIban { get; set; } = "";
        public string FileUniqueIdentifier   { get; set; }
        public string DestinationFullName { get; set; }
    }
    public enum StatusType
    {
        registered,
        confirmed,
        deleted,
        rejected,
        sent,
        sent_recieved,
        centralbank_rejected,
        rct_sent_recieved,
        rct_sent,
        ict_rcvd,
        ict_acpt,
        ict_rjcd
    }
}
